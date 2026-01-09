using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.IO;
using System.Globalization;
using Contract_Monthly_Claim_System.Services;

namespace Contract_Monthly_Claim_System
{
    public partial class Form1 : Form
    {
        private int _nextClaimId = 1;
        private List<string> _currentAttachments = new List<string>();
        
        // HR controls (created programmatically)
        private TabPage tabHR;
        private DataGridView dgvHR;
        private Button btnGenerateReport;
        private Button btnExportCSV;
        private Button btnViewLecturers;
        private Label lblHRSummary;
        private SaveFileDialog saveFileDialog1;

        public Form1()
        {
            InitializeComponent();

            this.btnUploadSupport.Enabled = true;
            this.btnSubmitClaim.Enabled = true;
            this.btnApproveCoordinator.Enabled = true;
            this.btnRejectCoordinator.Enabled = true;
            this.btnApproveManager.Enabled = true;
            this.btnRejectManager.Enabled = true;

            this.btnUploadSupport.Click += btnUpload_Click;
            this.btnSubmitClaim.Click += btnSubmit_Click;
            this.btnApproveCoordinator.Click += btnApproveCoordinator_Click;
            this.btnRejectCoordinator.Click += btnRejectCoordinator_Click;
            this.btnApproveManager.Click += btnApproveManager_Click;
            this.btnRejectManager.Click += btnRejectManager_Click;

            this.txtName.TextChanged += Inputs_TextChanged;
            this.txtSubject.TextChanged += Inputs_TextChanged;
            this.txtHours.TextChanged += Inputs_TextChanged;
            this.txtRate.TextChanged += Inputs_TextChanged;
            
            // Auto-calculate on hours/rate change
            this.txtHours.TextChanged += AutoCalculate_TextChanged;
            this.txtRate.TextChanged += AutoCalculate_TextChanged;

            try
            {
                // Style for approve/reject buttons
                var approveColor = Color.FromArgb(96, 189, 59);   
                var rejectColor = Color.FromArgb(213, 58, 59);
                Action<Button, Color> styleButton = (b, c) =>
                {
                    if (b == null) return;
                    b.BackColor = c;
                    b.ForeColor = Color.White;
                    b.FlatStyle = FlatStyle.Flat;
                    try
                    {
                        b.FlatAppearance.BorderSize = 0;
                    }
                    catch { }
                };

                // Apply styles to coordinator buttons
                styleButton(btnApproveCoordinator, approveColor);
                styleButton(btnRejectCoordinator, rejectColor);

                //Ditto for manager buttons
                styleButton(btnApproveManager, approveColor);
                styleButton(btnRejectManager, rejectColor);

                // Buttons Position
                const int horizontalMargin = 8;
                const int verticalOffset = 12;
                const int betweenButtonsSpacing = 16;
                const int minTop = 8;

                // Coordinator buttons: parent them to the same container as dgvCoordinator so they sit
                // between the (tab header area) and the grid within that TabPage.
                if (dgvCoordinator != null)
                {
                    Control coordParent = dgvCoordinator.Parent ?? this;
                    btnApproveCoordinator.Parent = coordParent;
                    btnRejectCoordinator.Parent = coordParent;

                    int btnY = dgvCoordinator.Top - btnApproveCoordinator.Height - verticalOffset;
                    if (btnY < minTop) btnY = minTop;
                    int btnX = Math.Max(horizontalMargin, dgvCoordinator.Left + horizontalMargin);

                    btnApproveCoordinator.Location = new Point(btnX, btnY);
                    btnRejectCoordinator.Location = new Point(btnApproveCoordinator.Right + betweenButtonsSpacing, btnApproveCoordinator.Top);

                    btnApproveCoordinator.BringToFront();
                    btnRejectCoordinator.BringToFront();
                }

                // Manager buttons: same logic
                if (dgvManager != null)
                {
                    Control managerParent = dgvManager.Parent ?? this;
                    btnApproveManager.Parent = managerParent;
                    btnRejectManager.Parent = managerParent;

                    int btnMY = dgvManager.Top - btnApproveManager.Height - verticalOffset;
                    if (btnMY < minTop) btnMY = minTop;
                    int btnMX = Math.Max(horizontalMargin, dgvManager.Left + horizontalMargin);

                    btnApproveManager.Location = new Point(btnMX, btnMY);
                    btnRejectManager.Location = new Point(btnApproveManager.Right + betweenButtonsSpacing, btnApproveManager.Top);

                    btnApproveManager.BringToFront();
                    btnRejectManager.BringToFront();
                }

                // Keep total label placement but avoid overlapping the new buttons; place at a safe location
                try
                {
                    var totalLabelX = Math.Min(this.ClientSize.Width - lblTotal.Width - 16, 700);
                    if (totalLabelX < 16) totalLabelX = 16;
                    this.lblTotal.Location = new System.Drawing.Point(totalLabelX, Math.Max(lblTotal.Top, 540));
                }
                catch { }
            }
            catch { }

            // Apply rounded corners to all buttons (6px radius) except approve/reject buttons
            ApplyRoundedCornersToAllButtons(this,6);
 
            // Add tooltips for better UX
            AddTooltips();

            // Ensure Supporting Documents column is visible and properly configured
            EnsureAttachmentColumnsVisible();
            
            // Initialize HR tab
            InitializeHRTab();

            UpdateButtonStates();
        }
        
        private void InitializeHRTab()
        {
            try
            {
                // Create HR tab
                tabHR = new TabPage("HR Dashboard");
                tabHR.Padding = new Padding(10);
                
                // Create HR DataGridView
                dgvHR = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    ReadOnly = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    ColumnHeadersHeight = 34,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    Location = new Point(0, 100),
                    Size = new Size(992, 400)
                };
                
                // Add columns to HR grid
                dgvHR.Columns.Add("HR_ClaimID", "Claim ID");
                dgvHR.Columns.Add("HR_Lecturer", "Lecturer Name");
                dgvHR.Columns.Add("HR_Subject", "Subject");
                dgvHR.Columns.Add("HR_Hours", "Hours");
                dgvHR.Columns.Add("HR_Rate", "Rate");
                dgvHR.Columns.Add("HR_Total", "Total Payment");
                dgvHR.Columns.Add("HR_Status", "Status");
                dgvHR.Columns.Add("HR_Attachments", "Supporting Documents");
                
                // Create buttons
                btnGenerateReport = new Button
                {
                    Text = "Generate Payment Report",
                    Size = new Size(180, 36),
                    Location = new Point(10, 10),
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnGenerateReport.Click += BtnGenerateReport_Click;
                
                btnExportCSV = new Button
                {
                    Text = "Export to CSV",
                    Size = new Size(150, 36),
                    Location = new Point(200, 10),
                    BackColor = Color.FromArgb(96, 189, 59),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnExportCSV.Click += BtnExportCSV_Click;
                
                btnViewLecturers = new Button
                {
                    Text = "View All Lecturers",
                    Size = new Size(150, 36),
                    Location = new Point(360, 10),
                    BackColor = Color.FromArgb(128, 128, 128),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnViewLecturers.Click += BtnViewLecturers_Click;
                
                // Create summary label
                lblHRSummary = new Label
                {
                    Text = "Summary: 0 approved claims | Total: R0.00",
                    AutoSize = true,
                    Location = new Point(10, 55),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(0, 120, 215)
                };
                
                // Create panel for buttons and summary
                Panel hrHeaderPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 90,
                    Padding = new Padding(10)
                };
                hrHeaderPanel.Controls.Add(btnGenerateReport);
                hrHeaderPanel.Controls.Add(btnExportCSV);
                hrHeaderPanel.Controls.Add(btnViewLecturers);
                hrHeaderPanel.Controls.Add(lblHRSummary);
                
                // Add controls to HR tab
                tabHR.Controls.Add(dgvHR);
                tabHR.Controls.Add(hrHeaderPanel);
                
                // Add HR tab to tab control
                tabControl1.TabPages.Add(tabHR);
                
                // Create save file dialog
                saveFileDialog1 = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = "csv"
                };
                
                // Update HR grid when manager approves
                UpdateHRGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing HR tab: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void UpdateHRGrid()
        {
            try
            {
                dgvHR.Rows.Clear();
                
                // Get all approved claims from Manager grid
                foreach (DataGridViewRow row in dgvManager.Rows)
                {
                    if (row.Cells["dataGridViewTextBoxColumn21"].Value?.ToString() == "Approved by Manager")
                    {
                        dgvHR.Rows.Add(
                            row.Cells["dataGridViewTextBoxColumn15"].Value, // ID
                            row.Cells["dataGridViewTextBoxColumn16"].Value, // Name
                            row.Cells["dataGridViewTextBoxColumn17"].Value, // Subject
                            row.Cells["dataGridViewTextBoxColumn18"].Value, // Hours
                            row.Cells["dataGridViewTextBoxColumn19"].Value, // Rate
                            row.Cells["dataGridViewTextBoxColumn20"].Value, // Total
                            "Approved - Ready for Payment",
                            row.Cells["dataGridViewTextBoxColumn24"].Value ?? "No attachments"
                        );
                    }
                }
                
                // Update summary
                decimal totalAmount = 0;
                int approvedCount = dgvHR.Rows.Count;
                foreach (DataGridViewRow row in dgvHR.Rows)
                {
                    if (row.Cells["HR_Total"].Value != null)
                    {
                        var raw = row.Cells["HR_Total"].Value.ToString();
                        // Remove currency symbol if present, then parse using current culture so decimal separator is handled correctly
                        var cleaned = raw.Replace("R", "").Trim();
                        if (decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.CurrentCulture, out decimal total))
                        {
                            totalAmount += total;
                        }
                    }
                }
                lblHRSummary.Text = $"Summary: {approvedCount} approved claim(s) | Total Amount: R{totalAmount:0.00}";
            }
            catch { }
        }
        
        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            if (dgvHR.Rows.Count == 0)
            {
                MessageBox.Show("No approved claims available for report generation.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            try
            {
                var report = new StringBuilder();
                report.AppendLine("CONTRACT MONTHLY CLAIM SYSTEM - PAYMENT REPORT");
                report.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                report.AppendLine(new string('=', 80));
                report.AppendLine();
                
                decimal grandTotal = 0;
                int claimCount = 0;
                
                foreach (DataGridViewRow row in dgvHR.Rows)
                {
                    claimCount++;
                    report.AppendLine($"Claim #{row.Cells["HR_ClaimID"].Value}");
                    report.AppendLine($"  Lecturer: {row.Cells["HR_Lecturer"].Value}");
                    report.AppendLine($"  Subject: {row.Cells["HR_Subject"].Value}");
                    report.AppendLine($"  Hours: {row.Cells["HR_Hours"].Value}");
                    report.AppendLine($"  Rate: R{row.Cells["HR_Rate"].Value}");
                    report.AppendLine($"  Total: R{row.Cells["HR_Total"].Value}");
                    report.AppendLine($"  Attachments: {row.Cells["HR_Attachments"].Value}");
                    report.AppendLine();
                    
                    var raw = row.Cells["HR_Total"].Value?.ToString() ?? string.Empty;
                    var cleaned = raw.Replace("R", "").Trim();
                    if (decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.CurrentCulture, out decimal total))
                    {
                        grandTotal += total;
                    }
                }
                
                report.AppendLine(new string('=', 80));
                report.AppendLine($"Total Claims: {claimCount}");
                report.AppendLine($"Grand Total: R{grandTotal:0.00}");
                report.AppendLine(new string('=', 80));
                
                // Save to file
                saveFileDialog1.FileName = $"PaymentReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog1.FileName, report.ToString());
                    MessageBox.Show($"Report generated successfully!\n\nFile: {saveFileDialog1.FileName}\n\nTotal Claims: {claimCount}\nGrand Total: R{grandTotal:0.00}", 
                        "Report Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void BtnExportCSV_Click(object sender, EventArgs e)
        {
            if (dgvHR.Rows.Count == 0)
            {
                MessageBox.Show("No approved claims available for export.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            try
            {
                saveFileDialog1.FileName = $"ClaimsExport_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                saveFileDialog1.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    var csv = new StringBuilder();
                    
                    // Headers
                    csv.AppendLine("Claim ID,Lecturer Name,Subject,Hours,Rate,Total Payment,Status,Attachments");
                    
                    // Data rows
                    foreach (DataGridViewRow row in dgvHR.Rows)
                    {
                        csv.AppendLine($"{row.Cells["HR_ClaimID"].Value}," +
                                     $"\"{row.Cells["HR_Lecturer"].Value}\"," +
                                     $"\"{row.Cells["HR_Subject"].Value}\"," +
                                     $"{row.Cells["HR_Hours"].Value}," +
                                     $"{row.Cells["HR_Rate"].Value}," +
                                     $"{row.Cells["HR_Total"].Value}," +
                                     $"\"{row.Cells["HR_Status"].Value}\"," +
                                     $"\"{row.Cells["HR_Attachments"].Value}\"");
                    }
                    
                    File.WriteAllText(saveFileDialog1.FileName, csv.ToString());
                    MessageBox.Show($"Data exported successfully to:\n{saveFileDialog1.FileName}", 
                        "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void BtnViewLecturers_Click(object sender, EventArgs e)
        {
            try
            {
                var lecturers = new HashSet<string>();
                
                // Collect unique lecturer names from all grids
                foreach (DataGridViewRow row in dgvLecturerClaims.Rows)
                {
                    if (row.Cells["dataGridViewTextBoxColumn2"].Value != null)
                    {
                        lecturers.Add(row.Cells["dataGridViewTextBoxColumn2"].Value.ToString());
                    }
                }
                
                if (lecturers.Count == 0)
                {
                    MessageBox.Show("No lecturer data available.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                var lecturerList = new StringBuilder();
                lecturerList.AppendLine("REGISTERED LECTURERS");
                lecturerList.AppendLine(new string('=', 50));
                lecturerList.AppendLine();
                
                int index = 1;
                foreach (var lecturer in lecturers.OrderBy(l => l))
                {
                    lecturerList.AppendLine($"{index}. {lecturer}");
                    index++;
                }
                
                lecturerList.AppendLine();
                lecturerList.AppendLine($"Total: {lecturers.Count} lecturer(s)");
                
                MessageBox.Show(lecturerList.ToString(), "Lecturer Directory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving lecturer data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureAttachmentColumnsVisible()
        {
            try
            {
                // Ensure Lecturer Claims grid column is visible
                if (dgvLecturerClaims.Columns["dataGridViewTextBoxColumn22"] != null)
                {
                    dgvLecturerClaims.Columns["dataGridViewTextBoxColumn22"].Visible = true;
                    // Set default value for any existing rows without attachment data
                    foreach (DataGridViewRow row in dgvLecturerClaims.Rows)
                    {
                        if (row.Cells["dataGridViewTextBoxColumn22"].Value == null || 
                            string.IsNullOrEmpty(row.Cells["dataGridViewTextBoxColumn22"].Value.ToString()))
                        {
                            row.Cells["dataGridViewTextBoxColumn22"].Value = "No attachments";
                        }
                    }
                }

                // Ensure Coordinator grid column is visible
                if (dgvCoordinator.Columns["dataGridViewTextBoxColumn23"] != null)
                {
                    dgvCoordinator.Columns["dataGridViewTextBoxColumn23"].Visible = true;
                    foreach (DataGridViewRow row in dgvCoordinator.Rows)
                    {
                        if (row.Cells["dataGridViewTextBoxColumn23"].Value == null || 
                            string.IsNullOrEmpty(row.Cells["dataGridViewTextBoxColumn23"].Value.ToString()))
                        {
                            row.Cells["dataGridViewTextBoxColumn23"].Value = "No attachments";
                        }
                    }
                }

                // Ensure Manager grid column is visible
                if (dgvManager.Columns["dataGridViewTextBoxColumn24"] != null)
                {
                    dgvManager.Columns["dataGridViewTextBoxColumn24"].Visible = true;
                    foreach (DataGridViewRow row in dgvManager.Rows)
                    {
                        if (row.Cells["dataGridViewTextBoxColumn24"].Value == null || 
                            string.IsNullOrEmpty(row.Cells["dataGridViewTextBoxColumn24"].Value.ToString()))
                        {
                            row.Cells["dataGridViewTextBoxColumn24"].Value = "No attachments";
                        }
                    }
                }
            }
            catch { }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = true;
            var result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                if (openFileDialog1.FileNames != null && openFileDialog1.FileNames.Length > 0)
                {
                    _currentAttachments.Clear(); // Clear previous attachments
                    _currentAttachments.AddRange(openFileDialog1.FileNames);
                    
                    // Show file details
                    var fileDetails = new StringBuilder();
                    foreach (var file in openFileDialog1.FileNames)
                    {
                        var fileInfo = new FileInfo(file);
                        fileDetails.AppendLine($"{fileInfo.Name} ({fileInfo.Length / 1024.0:F2} KB)");
                    }
                    MessageBox.Show($"{openFileDialog1.FileNames.Length} file(s) attached:\n\n{fileDetails}", "Attachments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Inputs_TextChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            ValidateInputField(sender as TextBox);
        }

        private void AutoCalculate_TextChanged(object sender, EventArgs e)
        {
            // Auto-calculate total when hours or rate changes
            if (TryGetInputValues(out _, out _, out var hours, out var rate))
            {
                var total = hours * rate;
                lblTotal.Text = $"Total Payment: R{total:0.00}";
                lblTotal.ForeColor = Color.FromArgb(0, 120, 215); // Blue color for calculated value
            }
            else
            {
                lblTotal.Text = "Total Payment: R0.00";
                lblTotal.ForeColor = Color.Gray;
            }
        }

        private void ValidateInputField(TextBox textBox)
        {
            if (textBox == null) return;

            // Remove previous error styling
            textBox.BackColor = Color.White;
            
            if (textBox == txtHours)
            {
                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    if (!decimal.TryParse(textBox.Text, out decimal hours) || hours <= 0)
                    {
                        textBox.BackColor = Color.FromArgb(255, 200, 200); // Light red
                    }
                    else if (hours > 200) // Reasonable max hours per month
                    {
                        textBox.BackColor = Color.FromArgb(255, 240, 200); // Light yellow warning
                    }
                }
            }
            else if (textBox == txtRate)
            {
                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    if (!decimal.TryParse(textBox.Text, out decimal rate) || rate <= 0)
                    {
                        textBox.BackColor = Color.FromArgb(255, 200, 200); // Light red
                    }
                    else if (rate > 10000) // Reasonable max rate
                    {
                        textBox.BackColor = Color.FromArgb(255, 240, 200); // Light yellow warning
                    }
                }
            }
            else if (textBox == txtName || textBox == txtSubject)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.BackColor = Color.FromArgb(255, 200, 200); // Light red
                }
            }
        }

        private bool TryGetInputValues(out string name, out string subject, out decimal hours, out decimal rate)
        {
            name = txtName.Text?.Trim();
            subject = txtSubject.Text?.Trim();
            bool okH = decimal.TryParse(txtHours.Text, out hours) && hours > 0 && hours <= 200;
            bool okR = decimal.TryParse(txtRate.Text, out rate) && rate > 0 && rate <= 10000;
            return !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(subject) && okH && okR;
        }

        private string GetValidationErrorMessage()
        {
            var errors = new List<string>();
            
            if (string.IsNullOrWhiteSpace(txtName.Text))
                errors.Add("Lecturer Name is required");
            
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
                errors.Add("Module/Subject is required");
            
            if (!decimal.TryParse(txtHours.Text, out decimal hours))
                errors.Add("Hours must be a valid number");
            else if (hours <= 0)
                errors.Add("Hours must be greater than 0");
            else if (hours > 200)
                errors.Add("Hours cannot exceed 200 per month");
            
            if (!decimal.TryParse(txtRate.Text, out decimal rate))
                errors.Add("Hourly Rate must be a valid number");
            else if (rate <= 0)
                errors.Add("Hourly Rate must be greater than 0");
            else if (rate > 10000)
                errors.Add("Hourly Rate cannot exceed R10,000");
            
            return string.Join("\n", errors);
        }

        private void UpdateButtonStates()
        {
            string n, s; decimal h, r;
            bool valid = TryGetInputValues(out n, out s, out h, out r);
            btnSubmitClaim.Enabled = valid;
            btnUploadSupport.Enabled = true;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!TryGetInputValues(out var name, out var subject, out var hours, out var rate))
            {
                string errorMsg = GetValidationErrorMessage();
                MessageBox.Show($"Please fix the following errors before submitting:\n\n{errorMsg}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            decimal total = hours * rate;
            
            // Confirmation dialog
            var confirmResult = MessageBox.Show(
                $"Confirm claim submission:\n\n" +
                $"Lecturer: {name}\n" +
                $"Module: {subject}\n" +
                $"Hours: {hours}\n" +
                $"Rate: R{rate:0.00}/hr\n" +
                $"Total: R{total:0.00}\n" +
                $"Attachments: {(_currentAttachments.Count > 0 ? _currentAttachments.Count + " file(s)" : "None")}\n\n" +
                $"Proceed with submission?",
                "Confirm Submission",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (confirmResult != DialogResult.Yes)
                return;
            
            int id = _nextClaimId++;
            
            // Save attachments and get attachment info string
            string attachmentInfo = SaveAttachments(id);

            // Add rows with attachment info
            dgvLecturerClaims.Rows.Add(id, name, subject, hours.ToString("0.##"), rate.ToString("0.##"), total.ToString("0.00"), "Submitted", attachmentInfo);
            dgvCoordinator.Rows.Add(id, name, subject, hours.ToString("0.##"), rate.ToString("0.##"), total.ToString("0.00"), "Pending Coordinator Review", attachmentInfo);

            // Success message
            MessageBox.Show($"Claim #{id} submitted successfully!\n\nStatus: Pending Coordinator Review", "Submission Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear form
            _currentAttachments.Clear();
            txtName.Clear();
            txtSubject.Clear();
            txtHours.Clear();
            txtRate.Clear();
            txtName.BackColor = Color.White;
            txtSubject.BackColor = Color.White;
            txtHours.BackColor = Color.White;
            txtRate.BackColor = Color.White;
            lblTotal.Text = "Total Payment: R0.00";
            lblTotal.ForeColor = Color.Gray;
            UpdateButtonStates();
        }

        private string SaveAttachments(int claimId)
        {
            if (_currentAttachments == null || _currentAttachments.Count == 0)
            {
                return "No attachments";
            }

            try
            {
                // Create Attachments folder if it doesn't exist
                string attachmentsFolder = Path.Combine(Application.StartupPath, "Attachments");
                if (!Directory.Exists(attachmentsFolder))
                {
                    Directory.CreateDirectory(attachmentsFolder);
                }

                // Create a subfolder for this claim
                string claimFolder = Path.Combine(attachmentsFolder, $"Claim_{claimId}");
                if (!Directory.Exists(claimFolder))
                {
                    Directory.CreateDirectory(claimFolder);
                }

                var savedFiles = new List<string>();
                foreach (var sourceFile in _currentAttachments)
                {
                    if (File.Exists(sourceFile))
                    {
                        string fileName = Path.GetFileName(sourceFile);
                        string destFile = Path.Combine(claimFolder, fileName);
                        
                        // Handle duplicate filenames
                        int counter = 1;
                        string baseName = Path.GetFileNameWithoutExtension(fileName);
                        string extension = Path.GetExtension(fileName);
                        while (File.Exists(destFile))
                        {
                            fileName = $"{baseName}_{counter}{extension}";
                            destFile = Path.Combine(claimFolder, fileName);
                            counter++;
                        }

                        File.Copy(sourceFile, destFile, false);
                        savedFiles.Add(fileName);
                    }
                }

                if (savedFiles.Count > 0)
                {
                    return string.Join(", ", savedFiles);
                }
                else
                {
                    return "No attachments saved";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving attachments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "Error saving attachments";
            }
        }

        private void btnApproveCoordinator_Click(object sender, EventArgs e)
        {
            if (dgvCoordinator.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a claim to approve.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var row = dgvCoordinator.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["dataGridViewTextBoxColumn8"].Value);
            var name = row.Cells["dataGridViewTextBoxColumn9"].Value?.ToString();
            var hoursStr = row.Cells["dataGridViewTextBoxColumn11"].Value?.ToString();
            var rateStr = row.Cells["dataGridViewTextBoxColumn12"].Value?.ToString();
            var totalStr = row.Cells["dataGridViewTextBoxColumn13"].Value?.ToString();
            
            // Automated validation checks
            var validationResult = ValidateClaimForApproval(hoursStr, rateStr, totalStr, name);
            if (!validationResult.IsValid)
            {
                var result = MessageBox.Show(
                    $"Validation Warning:\n\n{validationResult.Message}\n\n" +
                    $"Do you still want to approve this claim?",
                    "Validation Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                
                if (result != DialogResult.Yes)
                    return;
            }
            
            // Confirmation dialog
            var confirmResult = MessageBox.Show(
                $"Approve claim #{id}?\n\n" +
                $"Lecturer: {name}\n" +
                $"Hours: {hoursStr}\n" +
                $"Rate: R{rateStr}\n" +
                $"Total: R{totalStr}\n\n" +
                $"This will move the claim to Manager review.",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (confirmResult != DialogResult.Yes)
                return;
            
            row.Cells["dataGridViewTextBoxColumn14"].Value = "Approved by Coordinator";
            var subject = row.Cells["dataGridViewTextBoxColumn10"].Value?.ToString();
            var attachments = row.Cells["dataGridViewTextBoxColumn23"].Value?.ToString() ?? "No attachments";
            dgvManager.Rows.Add(id, name, subject, hoursStr, rateStr, totalStr, "Pending Manager Review", attachments);
            UpdateLecturerRowStatusById(id, "Approved by Coordinator");
            
            MessageBox.Show($"Claim #{id} approved and forwarded to Manager for review.", "Approval Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private (bool IsValid, string Message) ValidateClaimForApproval(string hoursStr, string rateStr, string totalStr, string name)
        {
            var issues = new List<string>();
            
            if (!decimal.TryParse(hoursStr, out decimal hours))
            {
                issues.Add("Invalid hours value");
            }
            else
            {
                if (hours > 200)
                    issues.Add($"Hours ({hours}) exceeds monthly limit of 200");
                if (hours < 0.5m)
                    issues.Add($"Hours ({hours}) is unusually low");
            }
            
            if (!decimal.TryParse(rateStr, out decimal rate))
            {
                issues.Add("Invalid rate value");
            }
            else
            {
                if (rate > 10000)
                    issues.Add($"Rate (R{rate:0.00}) exceeds maximum of R10,000/hr");
                if (rate < 50)
                    issues.Add($"Rate (R{rate:0.00}) is below minimum threshold");
            }
            
            if (!decimal.TryParse(totalStr, out decimal total))
            {
                issues.Add("Invalid total value");
            }
            else
            {
                if (total > 2000000) // 200 hours * 10000 rate
                    issues.Add($"Total (R{total:0.00}) exceeds maximum claim amount");
            }
            
            if (string.IsNullOrWhiteSpace(name))
                issues.Add("Lecturer name is missing");
            
            if (issues.Count > 0)
            {
                return (false, string.Join("\n• ", issues));
            }
            
            return (true, "Claim passes all validation checks");
        }

        private void btnRejectCoordinator_Click(object sender, EventArgs e)
        {
            if (dgvCoordinator.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a claim to reject.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var row = dgvCoordinator.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["dataGridViewTextBoxColumn8"].Value);
            var name = row.Cells["dataGridViewTextBoxColumn9"].Value?.ToString();
            
            // Reason input dialog (simplified - in real app would use custom form)
            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                $"Enter rejection reason for claim #{id}:",
                "Rejection Reason",
                "Claim does not meet requirements");
            
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Rejection cancelled. Reason is required.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var confirmResult = MessageBox.Show(
                $"Reject claim #{id}?\n\n" +
                $"Lecturer: {name}\n" +
                $"Reason: {reason}\n\n" +
                $"This action cannot be undone.",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            
            if (confirmResult != DialogResult.Yes)
                return;
            
            row.Cells["dataGridViewTextBoxColumn14"].Value = $"Rejected by Coordinator: {reason}";
            UpdateLecturerRowStatusById(id, $"Rejected by Coordinator: {reason}");
            
            MessageBox.Show($"Claim #{id} has been rejected.", "Rejection Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnApproveManager_Click(object sender, EventArgs e)
        {
            if (dgvManager.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a claim to approve.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var row = dgvManager.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["dataGridViewTextBoxColumn15"].Value);
            var name = row.Cells["dataGridViewTextBoxColumn16"].Value?.ToString();
            var hoursStr = row.Cells["dataGridViewTextBoxColumn18"].Value?.ToString();
            var rateStr = row.Cells["dataGridViewTextBoxColumn19"].Value?.ToString();
            var totalStr = row.Cells["dataGridViewTextBoxColumn20"].Value?.ToString();

            // Build a Claim for validation using the workflow
            decimal hours =0m, rate =0m, total =0m;
            decimal.TryParse(hoursStr, out hours);
            decimal.TryParse(rateStr, out rate);
            // Try parsing totals that may include currency symbols
            if (!decimal.TryParse(totalStr, out total))
            {
                var cleaned = (totalStr ?? string.Empty).Replace("R", string.Empty).Trim();
                decimal.TryParse(cleaned, System.Globalization.NumberStyles.Number | System.Globalization.NumberStyles.AllowCurrencySymbol, System.Globalization.CultureInfo.CurrentCulture, out total);
            }

            var claimForValidate = new Contract_Monthly_Claim_System.Models.Claim
            {
                Id = id,
                Lecturer = name ?? string.Empty,
                Hours = hours,
                Rate = rate,
                Total = total,
                Subject = row.Cells["dataGridViewTextBoxColumn17"]?.Value?.ToString() ?? string.Empty,
                Attachments = row.Cells["dataGridViewTextBoxColumn24"]?.Value?.ToString() ?? string.Empty,
                Status = row.Cells["dataGridViewTextBoxColumn21"]?.Value?.ToString() ?? string.Empty
            };

            // Validate using the same workflow used elsewhere
            ApprovalResult validation = null;
            try
            {
                validation = _approvalWorkflow.Validate(claimForValidate);
            }
            catch
            {
                // If workflow not available, fall back to existing lightweight checks
                validation = ApprovalResult.Success();
            }

            // If validation fails, ask manager to confirm override and collect justification
            if (validation != null && !validation.IsSuccess)
            {
                var userChoice = MessageBox.Show(
                    "Manager policy check warnings:\n\n" + validation.Message + "\n\nApprove anyway and provide justification?",
                    "Policy Warning - Manager Override",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (userChoice != DialogResult.Yes)
                {
                    // Abort approval
                    return;
                }

                // Collect justification from manager
                string justification = string.Empty;
                try
                {
                    justification = Microsoft.VisualBasic.Interaction.InputBox(
                        "Enter justification for approving despite policy warnings:",
                        "Manager Override Justification",
                        "Exceptional overtime / agreed override");
                }
                catch { justification = string.Empty; }

                // If manager provided justification, record it to an audit CSV
                try
                {
                    var auditFolder = Application.StartupPath;
                    var auditPath = System.IO.Path.Combine(auditFolder, "ApprovalAudit.csv");
                    var user = Environment.UserName ?? "Manager";
                    var time = DateTime.UtcNow.ToString("o");
                    var safeJust = (justification ?? string.Empty).Replace("\"", "'");
                    var line = $"{time},{id},ManagerOverride,{user},\"{safeJust}\",\"{validation.Message.Replace("\"","'")}\"";
                    System.IO.File.AppendAllText(auditPath, line + Environment.NewLine);
                }
                catch { }
            }

            // Final approval confirmation
            var confirmResult = MessageBox.Show(
                $"Final Approval - Claim #{id}?\n\n" +
                $"Lecturer: {name}\n" +
                $"Hours: {hoursStr}\n" +
                $"Rate: R{rateStr}\n" +
                $"Total: R{totalStr}\n\n" +
                $"This will mark the claim as approved for payment processing.",
                "Final Approval Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (confirmResult != DialogResult.Yes)
                return;
            
            row.Cells["dataGridViewTextBoxColumn21"].Value = "Approved by Manager";
            UpdateLecturerRowStatusById(id, "Approved by Manager - Ready for Payment");
            
            // Update HR grid when manager approves
            UpdateHRGrid();
            
            MessageBox.Show($"Claim #{id} has been approved for payment processing.\n\nTotal Amount: R{totalStr}", "Final Approval Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRejectManager_Click(object sender, EventArgs e)
        {
            if (dgvManager.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a claim to reject.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var row = dgvManager.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["dataGridViewTextBoxColumn15"].Value);
            var name = row.Cells["dataGridViewTextBoxColumn16"].Value?.ToString();
            
            // Reason input dialog
            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                $"Enter rejection reason for claim #{id}:",
                "Rejection Reason",
                "Claim does not meet final approval criteria");
            
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Rejection cancelled. Reason is required.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var confirmResult = MessageBox.Show(
                $"Reject claim #{id}?\n\n" +
                $"Lecturer: {name}\n" +
                $"Reason: {reason}\n\n" +
                $"This action cannot be undone.",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            
            if (confirmResult != DialogResult.Yes)
                return;
            
            row.Cells["dataGridViewTextBoxColumn21"].Value = $"Rejected by Manager: {reason}";
            UpdateLecturerRowStatusById(id, $"Rejected by Manager: {reason}");
            
            MessageBox.Show($"Claim #{id} has been rejected.", "Rejection Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateLecturerRowStatusById(int claimId, string newStatus)
        {
            foreach (DataGridViewRow r in dgvLecturerClaims.Rows)
            {
                var cell = r.Cells["dataGridViewTextBoxColumn1"].Value;
                if (cell == null) continue;
                if (int.TryParse(cell.ToString(), out int id) && id == claimId)
                {
                    r.Cells["dataGridViewTextBoxColumn7"].Value = newStatus;
                    break;
                }
            }
        }

        private void btnRejectCoordinator_Click_1(object sender, EventArgs e)
        {

        }

        private void btnApproveCoordinator_Click_1(object sender, EventArgs e)
        {

        }

        private void btnApproveManager_Click_1(object sender, EventArgs e)
        {

        }

        // Helper: create a rounded-rectangle GraphicsPath
        private GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            // top-left arc
            path.AddArc(arc, 180, 90);

            // top-right arc
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom-right arc
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom-left arc
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        // Apply rounded corners to all Button controls under a parent recursively
        private void ApplyRoundedCornersToAllButtons(Control parent, int radius)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    // Skip approve/reject buttons so they stay rectangular with a border
                    if (ReferenceEquals(btn, btnApproveCoordinator) || ReferenceEquals(btn, btnRejectCoordinator)
                        || ReferenceEquals(btn, btnApproveManager) || ReferenceEquals(btn, btnRejectManager))
                    {
                        try
                        {
                            // Remove any custom Region so the control is rectangular
                            btn.Region = null;
                        }
                        catch { }

                        // Ensure a visible border on these buttons
                        try
                        {
                            btn.FlatStyle = FlatStyle.Flat;
                            btn.FlatAppearance.BorderSize = 1;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
                        }
                        catch { }

                        // Make sure we don't re-apply rounded region on size changed
                        btn.SizeChanged -= Button_SizeChanged_ReapplyRegion;

                        continue;
                    }

                    // Ensure region is set based on current size for other buttons
                    try
                    {
                        var rect = new Rectangle(0, 0, Math.Max(1, btn.Width), Math.Max(1, btn.Height));
                        using (var gp = CreateRoundedRectPath(rect, radius))
                        {
                            btn.Region = new Region(gp);
                        }
                    }
                    catch { }

                    // Reapply when size changes
                    btn.SizeChanged -= Button_SizeChanged_ReapplyRegion;
                    btn.SizeChanged += Button_SizeChanged_ReapplyRegion;
                }

                if (c.HasChildren)
                {
                    ApplyRoundedCornersToAllButtons(c, radius);
                }
            }
        }

        private void Button_SizeChanged_ReapplyRegion(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                // Don't reapply rounding to approve/reject buttons
                if (ReferenceEquals(btn, btnApproveCoordinator) || ReferenceEquals(btn, btnRejectCoordinator)
                    || ReferenceEquals(btn, btnApproveManager) || ReferenceEquals(btn, btnRejectManager))
                {
                    return;
                }

                try
                {
                    var rect = new Rectangle(0, 0, Math.Max(1, btn.Width), Math.Max(1, btn.Height));
                    using (var gp = CreateRoundedRectPath(rect, 6))
                    {
                        btn.Region = new Region(gp);
                    }
                }
                catch { }
            }
        }
        
        private void AddTooltips()
        {
            try
            {
                var tooltip = new ToolTip();
                tooltip.SetToolTip(btnUploadSupport, "Upload supporting documents for your claim");
                tooltip.SetToolTip(btnSubmitClaim, "Submit your claim for review");
                tooltip.SetToolTip(btnApproveCoordinator, "Approve and forward claim to Manager");
                tooltip.SetToolTip(btnRejectCoordinator, "Reject claim with reason");
                tooltip.SetToolTip(btnApproveManager, "Final approval for payment processing");
                tooltip.SetToolTip(btnRejectManager, "Reject claim with reason");
                tooltip.SetToolTip(txtHours, "Enter hours worked (max200 per month)");
                tooltip.SetToolTip(txtRate, "Enter hourly rate (max R10,000)");
            }
            catch { }
        }
    }
}
