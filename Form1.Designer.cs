using System.Drawing;
using System.Windows.Forms;

namespace Contract_Monthly_Claim_System
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl1;
        private TabPage tabLecturer;
        private TabPage tabCoordinator;
        private TabPage tabManager;

        // Lecturer controls
        private TableLayoutPanel tlpLecturerInput;
        private Label lblName;
        private Label lblSubject;
        private Label lblHours;
        private Label lblRate;
        private TextBox txtName;
        private TextBox txtSubject;
        private TextBox txtHours;
        private TextBox txtRate;
        private Button btnUploadSupport;
        private Button btnSubmitClaim;
        private DataGridView dgvLecturerClaims;
        private Label lblTotal;
        private OpenFileDialog openFileDialog1;

        // Coordinator controls
        private DataGridView dgvCoordinator;
        private Button btnApproveCoordinator;
        private Button btnRejectCoordinator;

        // Manager controls
        private DataGridView dgvManager;
        private Button btnApproveManager;
        private Button btnRejectManager;
        
        // Condition to clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLecturer = new System.Windows.Forms.TabPage();
            this.tlpLecturerInput = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.btnUploadSupport = new System.Windows.Forms.Button();
            this.btnSubmitClaim = new System.Windows.Forms.Button();
            this.dgvLecturerClaims = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.tabCoordinator = new System.Windows.Forms.TabPage();
            this.dgvCoordinator = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnApproveCoordinator = new System.Windows.Forms.Button();
            this.btnRejectCoordinator = new System.Windows.Forms.Button();
            this.tabManager = new System.Windows.Forms.TabPage();
            this.dgvManager = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnApproveManager = new System.Windows.Forms.Button();
            this.btnRejectManager = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tabControl1.SuspendLayout();
            this.tabLecturer.SuspendLayout();
            this.tlpLecturerInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLecturerClaims)).BeginInit();
            this.tabCoordinator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoordinator)).BeginInit();
            this.tabManager.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManager)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLecturer);
            this.tabControl1.Controls.Add(this.tabCoordinator);
            this.tabControl1.Controls.Add(this.tabManager);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1000, 620);
            this.tabControl1.TabIndex = 0;
            // 
            // tabLecturer
            // 
            this.tabLecturer.Controls.Add(this.tlpLecturerInput);
            this.tabLecturer.Controls.Add(this.btnUploadSupport);
            this.tabLecturer.Controls.Add(this.btnSubmitClaim);
            this.tabLecturer.Controls.Add(this.dgvLecturerClaims);
            this.tabLecturer.Controls.Add(this.lblTotal);
            this.tabLecturer.Location = new System.Drawing.Point(4, 34);
            this.tabLecturer.Name = "tabLecturer";
            this.tabLecturer.Padding = new System.Windows.Forms.Padding(10);
            this.tabLecturer.Size = new System.Drawing.Size(992, 582);
            this.tabLecturer.TabIndex = 0;
            this.tabLecturer.Text = "Lecturer Dashboard";
            // 
            // tlpLecturerInput
            // 
            this.tlpLecturerInput.ColumnCount = 2;
            this.tlpLecturerInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpLecturerInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLecturerInput.Controls.Add(this.lblName, 0, 0);
            this.tlpLecturerInput.Controls.Add(this.txtName, 1, 0);
            this.tlpLecturerInput.Controls.Add(this.lblSubject, 0, 1);
            this.tlpLecturerInput.Controls.Add(this.txtSubject, 1, 1);
            this.tlpLecturerInput.Controls.Add(this.lblHours, 0, 2);
            this.tlpLecturerInput.Controls.Add(this.txtHours, 1, 2);
            this.tlpLecturerInput.Controls.Add(this.lblRate, 0, 3);
            this.tlpLecturerInput.Controls.Add(this.txtRate, 1, 3);
            this.tlpLecturerInput.Location = new System.Drawing.Point(18, 18);
            this.tlpLecturerInput.Name = "tlpLecturerInput";
            this.tlpLecturerInput.RowCount = 4;
            this.tlpLecturerInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLecturerInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLecturerInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLecturerInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLecturerInput.Size = new System.Drawing.Size(620, 160);
            this.tlpLecturerInput.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName.Location = new System.Drawing.Point(3, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(114, 40);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Lecturer Name:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Location = new System.Drawing.Point(123, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(494, 31);
            this.txtName.TabIndex = 1;
            // 
            // lblSubject
            // 
            this.lblSubject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubject.Location = new System.Drawing.Point(3, 40);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(114, 40);
            this.lblSubject.TabIndex = 2;
            this.lblSubject.Text = "Module:";
            this.lblSubject.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSubject
            // 
            this.txtSubject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubject.Location = new System.Drawing.Point(123, 44);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(494, 31);
            this.txtSubject.TabIndex = 3;
            // 
            // lblHours
            // 
            this.lblHours.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHours.Location = new System.Drawing.Point(3, 80);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(114, 40);
            this.lblHours.TabIndex = 4;
            this.lblHours.Text = "Hours:";
            this.lblHours.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtHours
            // 
            this.txtHours.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHours.Location = new System.Drawing.Point(123, 84);
            this.txtHours.Name = "txtHours";
            this.txtHours.Size = new System.Drawing.Size(494, 31);
            this.txtHours.TabIndex = 5;
            // 
            // lblRate
            // 
            this.lblRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRate.Location = new System.Drawing.Point(3, 120);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(114, 40);
            this.lblRate.TabIndex = 6;
            this.lblRate.Text = "Hourly Rate:";
            this.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRate
            // 
            this.txtRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRate.Location = new System.Drawing.Point(123, 124);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(494, 31);
            this.txtRate.TabIndex = 7;
            // 
            // btnUploadSupport
            // 
            this.btnUploadSupport.Enabled = false;
            this.btnUploadSupport.Location = new System.Drawing.Point(660, 78);
            this.btnUploadSupport.Name = "btnUploadSupport";
            this.btnUploadSupport.Size = new System.Drawing.Size(224, 36);
            this.btnUploadSupport.TabIndex = 2;
            this.btnUploadSupport.Text = "Upload Supporting Documents";
            // 
            // btnSubmitClaim
            // 
            this.btnSubmitClaim.Enabled = false;
            this.btnSubmitClaim.Location = new System.Drawing.Point(660, 126);
            this.btnSubmitClaim.Name = "btnSubmitClaim";
            this.btnSubmitClaim.Size = new System.Drawing.Size(120, 36);
            this.btnSubmitClaim.TabIndex = 3;
            this.btnSubmitClaim.Text = "Submit Claim";
            // 
            // dgvLecturerClaims
            // 
            this.dgvLecturerClaims.AllowUserToAddRows = false;
            this.dgvLecturerClaims.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLecturerClaims.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLecturerClaims.ColumnHeadersHeight = 34;
            this.dgvLecturerClaims.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn22});
            this.dgvLecturerClaims.Location = new System.Drawing.Point(0, 350);
            this.dgvLecturerClaims.Name = "dgvLecturerClaims";
            this.dgvLecturerClaims.ReadOnly = true;
            this.dgvLecturerClaims.RowHeadersWidth = 62;
            this.dgvLecturerClaims.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLecturerClaims.Size = new System.Drawing.Size(992, 232);
            this.dgvLecturerClaims.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Claim ID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Lecturer Name";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Subject";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Hours Worked";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Hourly Rate";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Total Payment";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "Status";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn22
            // 
            this.dataGridViewTextBoxColumn22.HeaderText = "Supporting Documents";
            this.dataGridViewTextBoxColumn22.MinimumWidth = 150;
            this.dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            this.dataGridViewTextBoxColumn22.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(1512, 1002);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(255, 32);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total Payment: R0.00";
            // 
            // tabCoordinator
            // 
            this.tabCoordinator.Controls.Add(this.dgvCoordinator);
            this.tabCoordinator.Controls.Add(this.btnApproveCoordinator);
            this.tabCoordinator.Controls.Add(this.btnRejectCoordinator);
            this.tabCoordinator.Location = new System.Drawing.Point(4, 34);
            this.tabCoordinator.Name = "tabCoordinator";
            this.tabCoordinator.Padding = new System.Windows.Forms.Padding(10);
            this.tabCoordinator.Size = new System.Drawing.Size(992, 582);
            this.tabCoordinator.TabIndex = 1;
            this.tabCoordinator.Text = "Programme Coordinator";
            // 
            // dgvCoordinator
            // 
            this.dgvCoordinator.AllowUserToAddRows = false;
            this.dgvCoordinator.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCoordinator.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCoordinator.ColumnHeadersHeight = 34;
            this.dgvCoordinator.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn23});
            this.dgvCoordinator.Location = new System.Drawing.Point(0, 124);
            this.dgvCoordinator.Name = "dgvCoordinator";
            this.dgvCoordinator.ReadOnly = true;
            this.dgvCoordinator.RowHeadersWidth = 62;
            this.dgvCoordinator.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCoordinator.Size = new System.Drawing.Size(992, 458);
            this.dgvCoordinator.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Claim ID";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Lecturer Name";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "Subject";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.HeaderText = "Hours";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.HeaderText = "Rate";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.HeaderText = "Total";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.HeaderText = "Status";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn23
            // 
            this.dataGridViewTextBoxColumn23.HeaderText = "Supporting Documents";
            this.dataGridViewTextBoxColumn23.MinimumWidth = 150;
            this.dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            this.dataGridViewTextBoxColumn23.ReadOnly = true;
            // 
            // btnApproveCoordinator
            // 
            this.btnApproveCoordinator.Enabled = false;
            this.btnApproveCoordinator.Location = new System.Drawing.Point(760, 100);
            this.btnApproveCoordinator.Name = "btnApproveCoordinator";
            this.btnApproveCoordinator.Size = new System.Drawing.Size(120, 36);
            this.btnApproveCoordinator.TabIndex = 1;
            this.btnApproveCoordinator.Text = "Approve";
            // 
            // btnRejectCoordinator
            // 
            this.btnRejectCoordinator.Enabled = false;
            this.btnRejectCoordinator.Location = new System.Drawing.Point(760, 100);
            this.btnRejectCoordinator.Name = "btnRejectCoordinator";
            this.btnRejectCoordinator.Size = new System.Drawing.Size(120, 36);
            this.btnRejectCoordinator.TabIndex = 2;
            this.btnRejectCoordinator.Text = "Reject";
            // 
            // tabManager
            // 
            this.tabManager.Controls.Add(this.dgvManager);
            this.tabManager.Controls.Add(this.btnApproveManager);
            this.tabManager.Controls.Add(this.btnRejectManager);
            this.tabManager.Location = new System.Drawing.Point(4, 34);
            this.tabManager.Name = "tabManager";
            this.tabManager.Padding = new System.Windows.Forms.Padding(10);
            this.tabManager.Size = new System.Drawing.Size(992, 582);
            this.tabManager.TabIndex = 2;
            this.tabManager.Text = "Academic Manager";
            // 
            // dgvManager
            // 
            this.dgvManager.AllowUserToAddRows = false;
            this.dgvManager.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvManager.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvManager.ColumnHeadersHeight = 34;
            this.dgvManager.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn15,
            this.dataGridViewTextBoxColumn16,
            this.dataGridViewTextBoxColumn17,
            this.dataGridViewTextBoxColumn18,
            this.dataGridViewTextBoxColumn19,
            this.dataGridViewTextBoxColumn20,
            this.dataGridViewTextBoxColumn21,
            this.dataGridViewTextBoxColumn24});
            this.dgvManager.Location = new System.Drawing.Point(0, 117);
            this.dgvManager.Name = "dgvManager";
            this.dgvManager.ReadOnly = true;
            this.dgvManager.RowHeadersWidth = 62;
            this.dgvManager.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManager.Size = new System.Drawing.Size(992, 465);
            this.dgvManager.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.HeaderText = "Claim ID";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.HeaderText = "Lecturer Name";
            this.dataGridViewTextBoxColumn16.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            this.dataGridViewTextBoxColumn16.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn17
            // 
            this.dataGridViewTextBoxColumn17.HeaderText = "Subject";
            this.dataGridViewTextBoxColumn17.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            this.dataGridViewTextBoxColumn17.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn18
            // 
            this.dataGridViewTextBoxColumn18.HeaderText = "Hours";
            this.dataGridViewTextBoxColumn18.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            this.dataGridViewTextBoxColumn18.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn19
            // 
            this.dataGridViewTextBoxColumn19.HeaderText = "Rate";
            this.dataGridViewTextBoxColumn19.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            this.dataGridViewTextBoxColumn19.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn20
            // 
            this.dataGridViewTextBoxColumn20.HeaderText = "Total";
            this.dataGridViewTextBoxColumn20.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            this.dataGridViewTextBoxColumn20.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn21
            // 
            this.dataGridViewTextBoxColumn21.HeaderText = "Status";
            this.dataGridViewTextBoxColumn21.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            this.dataGridViewTextBoxColumn21.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn24
            // 
            this.dataGridViewTextBoxColumn24.HeaderText = "Supporting Documents";
            this.dataGridViewTextBoxColumn24.MinimumWidth = 150;
            this.dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
            this.dataGridViewTextBoxColumn24.ReadOnly = true;
            // 
            // btnApproveManager
            // 
            this.btnApproveManager.Enabled = false;
            this.btnApproveManager.Location = new System.Drawing.Point(760, 100);
            this.btnApproveManager.Name = "btnApproveManager";
            this.btnApproveManager.Size = new System.Drawing.Size(120, 36);
            this.btnApproveManager.TabIndex = 1;
            this.btnApproveManager.Text = "Approve";
            // 
            // btnRejectManager
            // 
            this.btnRejectManager.Enabled = false;
            this.btnRejectManager.Location = new System.Drawing.Point(760, 100);
            this.btnRejectManager.Name = "btnRejectManager";
            this.btnRejectManager.Size = new System.Drawing.Size(120, 36);
            this.btnRejectManager.TabIndex = 2;
            this.btnRejectManager.Text = "Reject";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|Word files (*.docx)|*.docx|All files (*.*)|*.*";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CMCS - Prototype (Part1) - UI Only";
            this.tabControl1.ResumeLayout(false);
            this.tabLecturer.ResumeLayout(false);
            this.tabLecturer.PerformLayout();
            this.tlpLecturerInput.ResumeLayout(false);
            this.tlpLecturerInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLecturerClaims)).EndInit();
            this.tabCoordinator.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoordinator)).EndInit();
            this.tabManager.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManager)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;
    }
}