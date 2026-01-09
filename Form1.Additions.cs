using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Services;

namespace Contract_Monthly_Claim_System
{
 public partial class Form1
 {
 // Simple shared in-memory repo and workflow used by added services
 private static readonly InMemoryApprovalRepository _approvalRepo = new InMemoryApprovalRepository();
 private static readonly ApprovalWorkflow _approvalWorkflow = new ApprovalWorkflow();
 private static readonly ApprovalProcessor _approvalProcessor = new ApprovalProcessor(_approvalWorkflow, _approvalRepo);

 // Coordinator automation controls (at runtime only)
 private Panel coordAutomationPanel;
 private NumericUpDown nudMaxHours;
 private NumericUpDown nudMaxRate;
 private CheckBox chkEnforcePolicy;
 private Button btnAutoVerifyClaims;
 private Button btnApproveSelectedAuto;
 private Button btnRejectSelectedAuto;
 private Button btnRunVerificationTests;
 // Manager enforcement checkbox
 private CheckBox chkManagerEnforcePolicy;
 private bool coordControlsInitialized = false;
 private Button btnSubmit;
 private Button btnUpload; // Add this field declaration at the top of your Form1 partial class, alongside other controls:

 // Called from existing submission logic of lecturer dash
 // Method converts a submitted row into a Claim object and stores it in the in-memory repository for automated processing on Coordinator & Manager Tab.
 public void AddClaimToWorkflow(int id, string lecturer, string subject, decimal hours, decimal rate, string attachments, string status)
 {
 var claim = new Claim
 {
 Id = id,
 Lecturer = lecturer ?? string.Empty,
 Subject = subject ?? string.Empty,
 Hours = hours,
 Rate = rate,
 Total = hours * rate,
 Attachments = attachments ?? string.Empty,
 Status = status ?? "Pending"
 };

 _approvalRepo.AddClaim(claim);
 }

 // Public helper to run auto-processing (e.g., call from a button or background timer).
 public void RunApprovalAutoProcess()
 {
 var processed = _approvalProcessor.AutoProcessPending();
 // Optionally reflect status back into the UI grids.
 foreach (var c in processed)
 {
 // Attempt to update any matching rows in the existing grids safely (no layout changes)
 try
 {
 foreach (DataGridViewRow r in dgvManager.Rows)
 {
 if (r.Cells["dataGridViewTextBoxColumn15"]?.Value == null) continue;
 if (int.TryParse(r.Cells["dataGridViewTextBoxColumn15"].Value.ToString(), out int rid) && rid == c.Id)
 {
 // Use the public Value property to update cell contents
 r.Cells["dataGridViewTextBoxColumn21"].Value = c.Status;
 }
 }

 foreach (DataGridViewRow r in dgvCoordinator.Rows)
 {
 if (r.Cells["dataGridViewTextBoxColumn8"]?.Value == null) continue;
 if (int.TryParse(r.Cells["dataGridViewTextBoxColumn8"].Value.ToString(), out int rid) && rid == c.Id)
 {
 r.Cells["dataGridViewTextBoxColumn14"].Value = c.Status;
 }
 }

 foreach (DataGridViewRow r in dgvLecturerClaims.Rows)
 {
 if (r.Cells["dataGridViewTextBoxColumn1"]?.Value == null) continue;
 if (int.TryParse(r.Cells["dataGridViewTextBoxColumn1"].Value.ToString(), out int rid) && rid == c.Id)
 {
 r.Cells["dataGridViewTextBoxColumn7"].Value = c.Status;
 }
 }
 }
 catch { }
 }

 // Refresh HR grid to pick up any manager approvals
 try { UpdateHRGrid(); } catch { }
 }

 // Ensure buttons added programmatically do not overlap existing controls.
 protected override void OnShown(EventArgs e)
 {
 base.OnShown(e);
 try
 {
 AdjustLayoutToPreventOverlap();
 EnsureCoordinatorAutomationControls();
 }
 catch { }
 }

 private void EnsureCoordinatorAutomationControls()
 {
 if (coordControlsInitialized) return;
 try
 {
 // Create a small panel at top of coordinator tab (non-destructive)
 coordAutomationPanel = new Panel
 {
 Height =72,
 Dock = DockStyle.Top,
 BackColor = Color.Transparent
 };

 // Max Hours
 var lblMaxH = new Label { Text = "Max Hours:", AutoSize = true, Location = new Point(8,14) };
 nudMaxHours = new NumericUpDown { Location = new Point(80,10), Width =60, Minimum =0, Maximum =1000, Value = (decimal)_approvalWorkflow.MaxHours };

 // Max Rate
 var lblMaxR = new Label { Text = "Max Rate:", AutoSize = true, Location = new Point(160,14) };
 nudMaxRate = new NumericUpDown { Location = new Point(224,10), Width =80, Minimum =0, Maximum =1000000, Value = (decimal)_approvalWorkflow.MaxRate, Increment =50 };

 // Enforce policy checkbox
 chkEnforcePolicy = new CheckBox { Text = "Enforce policy limits during auto-verify", AutoSize = true, Location = new Point(320,12), Checked = true };

 // Buttons
 btnAutoVerifyClaims = new Button { Text = "Auto-Verify", Size = new Size(100,30), Location = new Point(8,40) };
 btnAutoVerifyClaims.Click += BtnAutoVerifyClaims_Click;

 btnApproveSelectedAuto = new Button { Text = "Approve", Size = new Size(100,30), Location = new Point(120,40), BackColor = Color.FromArgb(96,189,59), ForeColor = Color.White };
 btnApproveSelectedAuto.Click += BtnApproveSelectedAuto_Click;

 btnRejectSelectedAuto = new Button { Text = "Reject", Size = new Size(100,30), Location = new Point(232,40), BackColor = Color.FromArgb(213,58,59), ForeColor = Color.White };
 btnRejectSelectedAuto.Click += BtnRejectSelectedAuto_Click;

 btnRunVerificationTests = new Button { Text = "Run Verification Tests", Size = new Size(160,30), Location = new Point(344,40) };
 btnRunVerificationTests.Click += BtnRunVerificationTests_Click;

 coordAutomationPanel.Controls.Add(lblMaxH);
 coordAutomationPanel.Controls.Add(nudMaxHours);
 coordAutomationPanel.Controls.Add(lblMaxR);
 coordAutomationPanel.Controls.Add(nudMaxRate);
 coordAutomationPanel.Controls.Add(chkEnforcePolicy);
 coordAutomationPanel.Controls.Add(btnAutoVerifyClaims);
 coordAutomationPanel.Controls.Add(btnApproveSelectedAuto);
 coordAutomationPanel.Controls.Add(btnRejectSelectedAuto);
 coordAutomationPanel.Controls.Add(btnRunVerificationTests);

 // Add panel to coordinator tab if available
 if (tabCoordinator != null)
 {
 // Insert at top and adjust dgvCoordinator location so it doesn't overlap
 tabCoordinator.Controls.Add(coordAutomationPanel);
 coordAutomationPanel.BringToFront();

 // Button overlapping contingency.
 try
 {
 if (btnApproveCoordinator != null) btnApproveCoordinator.Visible = false;
 if (btnRejectCoordinator != null) btnRejectCoordinator.Visible = false;
 }
 catch { }

 if (dgvCoordinator != null)
 {
 dgvCoordinator.Top = coordAutomationPanel.Bottom +4;
 dgvCoordinator.Height = Math.Max(100, tabCoordinator.Height - dgvCoordinator.Top -10);
 }
 }

 // Also hide manager's designer approve/reject buttons to avoid duplicates
 try
 {
 if (btnApproveManager != null) btnApproveManager.Visible = false;
 if (btnRejectManager != null) btnRejectManager.Visible = false;
 }
 catch { }

 // Create runtime manager approve/reject buttons so manager tab still has controls
 try
 {
 if (tabManager != null && dgvManager != null)
 {
 // compute safe position above dgvManager
 int mgrBtnY = dgvManager.Top -44; //36 height + margin
 if (mgrBtnY <8) mgrBtnY =8;
 int mgrBtnX = Math.Max(8, dgvManager.Left +8);

 // Manager enforcement checkbox (runtime)
 try
 {
 chkManagerEnforcePolicy = new CheckBox
 {
 Text = "Enforce policy for manager approvals",
 AutoSize = true,
 Location = new Point(mgrBtnX +260, mgrBtnY +6),
 Checked = true
 };
 tabManager.Controls.Add(chkManagerEnforcePolicy);
 chkManagerEnforcePolicy.BringToFront();
 }
 catch { }

 var btnMgrApprove = new Button
 {
 Text = "Approve",
 Size = new Size(120,36),
 BackColor = Color.FromArgb(96,189,59),
 ForeColor = Color.White,
 Location = new Point(mgrBtnX, mgrBtnY),
 FlatStyle = FlatStyle.Flat
 };
 var btnMgrReject = new Button
 {
 Text = "Reject",
 Size = new Size(120,36),
 BackColor = Color.FromArgb(213,58,59),
 ForeColor = Color.White,
 Location = new Point(btnMgrApprove.Right +12, btnMgrApprove.Top),
 FlatStyle = FlatStyle.Flat
 };

 // Wire to existing handlers so behavior is consistent
 btnMgrApprove.Click += (s, ea) =>
 {
 try { btnApproveManager_Click(s, ea); }
 catch { }
 };
 btnMgrReject.Click += (s, ea) =>
 {
 try { btnRejectManager_Click(s, ea); }
 catch { }
 };

 tabManager.Controls.Add(btnMgrApprove);
 tabManager.Controls.Add(btnMgrReject);
 btnMgrApprove.BringToFront();
 btnMgrReject.BringToFront();
 }
 }
 catch { }

 coordControlsInitialized = true;
 }
 catch { }
 }

        private void BtnAutoVerifyClaims_Click(object sender, EventArgs e)
        {
            // Update workflow thresholds from UI
            _approvalWorkflow.MaxHours = (decimal)nudMaxHours.Value;
            _approvalWorkflow.MaxRate = (decimal)nudMaxRate.Value;
            _approvalWorkflow.MinHours = _approvalWorkflow.MinHours; // keep defaults

            int autoVerified = 0;
            int warnings = 0;

            foreach (DataGridViewRow row in dgvCoordinator.Rows)
            {
                try
                {
                    if (row.Cells["dataGridViewTextBoxColumn8"]?.Value == null) continue;
                    if (!int.TryParse(row.Cells["dataGridViewTextBoxColumn8"].Value.ToString(), out int id)) continue;

                    var lecturer = row.Cells["dataGridViewTextBoxColumn9"]?.Value?.ToString() ?? string.Empty;
                    var subject = row.Cells["dataGridViewTextBoxColumn10"]?.Value?.ToString() ?? string.Empty;
                    decimal hours = ParseDecimalCell(row.Cells["dataGridViewTextBoxColumn11"]?.Value);
                    decimal rate = ParseDecimalCell(row.Cells["dataGridViewTextBoxColumn12"]?.Value);
                    decimal total = ParseDecimalCell(row.Cells["dataGridViewTextBoxColumn13"]?.Value);
                    var attachments = row.Cells["dataGridViewTextBoxColumn23"]?.Value?.ToString() ?? string.Empty;

                    var claim = new Claim { Id = id, Lecturer = lecturer, Subject = subject, Hours = hours, Rate = rate, Total = total, Attachments = attachments, Status = "Pending" };

                    var result = _approvalWorkflow.Validate(claim);
                    if (result.IsSuccess && chkEnforcePolicy.Checked)
                    {
                        // mark as auto-verified
                        row.Cells["dataGridViewTextBoxColumn14"].Value = "Auto-Verified";
                        autoVerified++;
                        // also add to in-memory repo and possibly auto-forward
                        _approvalRepo.AddClaim(claim);
                    }
                    else if (result.IsSuccess && !chkEnforcePolicy.Checked)
                    {
                        row.Cells["dataGridViewTextBoxColumn14"].Value = "Verified (policy not enforced)";
                        autoVerified++;
                        _approvalRepo.AddClaim(claim);
                    }
                    else
                    {
                        // warning
                        row.Cells["dataGridViewTextBoxColumn14"].Value = "Verification Warning";
                        warnings++;
                        _approvalRepo.AddClaim(claim);
                    }
                }
                catch { }
            }

    // Add this helper method to your Form1 partial class (anywhere in the class, e.g., near other helpers)
    private decimal ParseDecimalCell(object cellValue)
    {
        if (cellValue == null) return 0m;
        if (decimal.TryParse(cellValue.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result))
            return result;
        return 0m;
    }
}
