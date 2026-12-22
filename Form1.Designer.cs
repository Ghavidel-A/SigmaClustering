namespace PhylogeneticTree
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtDatasetPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AddToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.settingsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.checkUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.viewMyWebsiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewMyWebsiteToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sendMeEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sendCommentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.lblCAndVFreq = new System.Windows.Forms.Label();
            this.lblFreq = new System.Windows.Forms.Label();
            this.btnNormal = new System.Windows.Forms.Button();
            this.btnGetConstants = new System.Windows.Forms.Button();
            this.btnAbbreviate = new System.Windows.Forms.Button();
            this.btnDeleteSelectedSeqs = new System.Windows.Forms.Button();
            this.chxCheckAll = new System.Windows.Forms.CheckBox();
            this.radGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnlWaiting = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pbWaiting = new System.Windows.Forms.ProgressBar();
            this.txtClusters = new System.Windows.Forms.TextBox();
            this.alignedTabPage = new System.Windows.Forms.TabPage();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblFreqInAlign = new System.Windows.Forms.Label();
            this.dgvAlignment = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.panel6 = new System.Windows.Forms.Panel();
            this.txtSD = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtVariance = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMaxValue = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtMinValue = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDistanceMatrix = new System.Windows.Forms.DataGridView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.txtInterval = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.dgvSelectedSeqsInGraph = new System.Windows.Forms.DataGridView();
            this.rOWIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.k2PDISTANCEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.seq1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.seq2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gTYPEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pairwisedDNABindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnAbbrIDsInGraph = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.cmxGraphType = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnOpenCollection = new System.Windows.Forms.ToolStripSplitButton();
            this.openDatasetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importDatasetToCurrentOneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSaveCollection = new System.Windows.Forms.ToolStripSplitButton();
            this.saveDatasetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveTreeAsPdfFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonRun = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonStop = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnAlign = new System.Windows.Forms.ToolStripButton();
            this.btnCreateDistanceMAtrix = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonSettings = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonHelp = new System.Windows.Forms.ToolStripButton();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.pnlWaiting.SuspendLayout();
            this.alignedTabPage.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlignment)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistanceMatrix)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectedSeqsInGraph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pairwisedDNABindingSource)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtDatasetPath);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(741, 35);
            this.panel1.TabIndex = 0;
            // 
            // txtDatasetPath
            // 
            this.txtDatasetPath.BackColor = System.Drawing.Color.Lavender;
            this.txtDatasetPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDatasetPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDatasetPath.Location = new System.Drawing.Point(91, 9);
            this.txtDatasetPath.Multiline = true;
            this.txtDatasetPath.Name = "txtDatasetPath";
            this.txtDatasetPath.ReadOnly = true;
            this.txtDatasetPath.Size = new System.Drawing.Size(599, 18);
            this.txtDatasetPath.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Dataset File:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "Data set|*.fasta;*.gb;*.fas;*.faa";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.BackColor = System.Drawing.SystemColors.Control;
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(57, 23);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(149, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.X)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.Lavender;
            this.menuStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem1,
            this.helpToolStripMenuItem2});
            this.menuStrip.Location = new System.Drawing.Point(9, 9);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(186, 25);
            this.menuStrip.TabIndex = 12;
            this.menuStrip.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem1
            // 
            this.menuToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.AddToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.toolStripSeparator1,
            this.settingsToolStripMenuItem1,
            this.toolStripMenuItem2,
            this.exitToolStripMenuItem1});
            this.menuToolStripMenuItem1.Name = "menuToolStripMenuItem1";
            this.menuToolStripMenuItem1.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.M)));
            this.menuToolStripMenuItem1.Size = new System.Drawing.Size(39, 21);
            this.menuToolStripMenuItem1.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1407922050_HP_Documents_Folder_Dock_512;
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(242, 26);
            this.openToolStripMenuItem.Text = "&Open new dataset...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // AddToolStripMenuItem
            // 
            this.AddToolStripMenuItem.Name = "AddToolStripMenuItem";
            this.AddToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.AddToolStripMenuItem.Size = new System.Drawing.Size(242, 26);
            this.AddToolStripMenuItem.Text = "&Append a dataset...";
            this.AddToolStripMenuItem.Click += new System.EventHandler(this.AddToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Enabled = false;
            this.saveToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1407922207_50_Browser;
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(242, 26);
            this.saveToolStripMenuItem.Text = "&Save ...";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(239, 6);
            // 
            // settingsToolStripMenuItem1
            // 
            this.settingsToolStripMenuItem1.Image = global::PhylogeneticTree.Properties.Resources._1407926678_Streamline_76;
            this.settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            this.settingsToolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.settingsToolStripMenuItem1.Size = new System.Drawing.Size(242, 26);
            this.settingsToolStripMenuItem1.Text = "Settings...";
            this.settingsToolStripMenuItem1.Click += new System.EventHandler(this.settingsToolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(239, 6);
            // 
            // exitToolStripMenuItem1
            // 
            this.exitToolStripMenuItem1.Image = global::PhylogeneticTree.Properties.Resources._1356554450_cancel;
            this.exitToolStripMenuItem1.Name = "exitToolStripMenuItem1";
            this.exitToolStripMenuItem1.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.X)));
            this.exitToolStripMenuItem1.Size = new System.Drawing.Size(242, 26);
            this.exitToolStripMenuItem1.Text = "E&xit";
            this.exitToolStripMenuItem1.Click += new System.EventHandler(this.exitToolStripMenuItem1_Click);
            // 
            // helpToolStripMenuItem2
            // 
            this.helpToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem1,
            this.toolStripMenuItem3,
            this.checkUpdateToolStripMenuItem,
            this.toolStripMenuItem4,
            this.viewMyWebsiteToolStripMenuItem,
            this.aboutToolStripMenuItem1,
            this.sendCommentToolStripMenuItem});
            this.helpToolStripMenuItem2.Name = "helpToolStripMenuItem2";
            this.helpToolStripMenuItem2.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.H)));
            this.helpToolStripMenuItem2.Size = new System.Drawing.Size(47, 21);
            this.helpToolStripMenuItem2.Text = "&Help";
            // 
            // helpToolStripMenuItem1
            // 
            this.helpToolStripMenuItem1.Image = global::PhylogeneticTree.Properties.Resources._1356551545_help;
            this.helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            this.helpToolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.helpToolStripMenuItem1.Size = new System.Drawing.Size(190, 26);
            this.helpToolStripMenuItem1.Text = "Help";
            this.helpToolStripMenuItem1.Click += new System.EventHandler(this.helpToolStripMenuItem1_Click_1);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(187, 6);
            // 
            // checkUpdateToolStripMenuItem
            // 
            this.checkUpdateToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources.available_updates;
            this.checkUpdateToolStripMenuItem.Name = "checkUpdateToolStripMenuItem";
            this.checkUpdateToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.checkUpdateToolStripMenuItem.Text = "Check For Updates";
            this.checkUpdateToolStripMenuItem.Click += new System.EventHandler(this.checkUpdateToolStripMenuItem_Click_1);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(187, 6);
            // 
            // viewMyWebsiteToolStripMenuItem
            // 
            this.viewMyWebsiteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewMyWebsiteToolStripMenuItem1,
            this.sendMeEmailToolStripMenuItem});
            this.viewMyWebsiteToolStripMenuItem.Name = "viewMyWebsiteToolStripMenuItem";
            this.viewMyWebsiteToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.viewMyWebsiteToolStripMenuItem.Text = "Contact Me";
            // 
            // viewMyWebsiteToolStripMenuItem1
            // 
            this.viewMyWebsiteToolStripMenuItem1.Image = global::PhylogeneticTree.Properties.Resources.Systems_Ie_icon;
            this.viewMyWebsiteToolStripMenuItem1.Name = "viewMyWebsiteToolStripMenuItem1";
            this.viewMyWebsiteToolStripMenuItem1.Size = new System.Drawing.Size(180, 26);
            this.viewMyWebsiteToolStripMenuItem1.Text = "View My Website";
            this.viewMyWebsiteToolStripMenuItem1.Click += new System.EventHandler(this.viewMyWebsiteToolStripMenuItem1_Click_1);
            // 
            // sendMeEmailToolStripMenuItem
            // 
            this.sendMeEmailToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1356554890_MAIL;
            this.sendMeEmailToolStripMenuItem.Name = "sendMeEmailToolStripMenuItem";
            this.sendMeEmailToolStripMenuItem.Size = new System.Drawing.Size(180, 26);
            this.sendMeEmailToolStripMenuItem.Text = "Send Me Email";
            this.sendMeEmailToolStripMenuItem.Click += new System.EventHandler(this.sendMeEmailToolStripMenuItem_Click_1);
            // 
            // aboutToolStripMenuItem1
            // 
            this.aboutToolStripMenuItem1.Image = global::PhylogeneticTree.Properties.Resources.Very_Basic_About_icon;
            this.aboutToolStripMenuItem1.Name = "aboutToolStripMenuItem1";
            this.aboutToolStripMenuItem1.Size = new System.Drawing.Size(190, 26);
            this.aboutToolStripMenuItem1.Text = "About";
            this.aboutToolStripMenuItem1.Click += new System.EventHandler(this.aboutToolStripMenuItem1_Click_1);
            // 
            // sendCommentToolStripMenuItem
            // 
            this.sendCommentToolStripMenuItem.Name = "sendCommentToolStripMenuItem";
            this.sendCommentToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.sendCommentToolStripMenuItem.Text = "Send Comment";
            this.sendCommentToolStripMenuItem.Click += new System.EventHandler(this.sendCommentToolStripMenuItem_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.alignedTabPage);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tabControl1.Location = new System.Drawing.Point(14, 46);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(761, 510);
            this.tabControl1.TabIndex = 9;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Lavender;
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.btnNormal);
            this.tabPage1.Controls.Add(this.btnGetConstants);
            this.tabPage1.Controls.Add(this.btnAbbreviate);
            this.tabPage1.Controls.Add(this.btnDeleteSelectedSeqs);
            this.tabPage1.Controls.Add(this.chxCheckAll);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Controls.Add(this.radGridView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(753, 482);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Sequences";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Lavender;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lblCAndVFreq);
            this.panel2.Controls.Add(this.lblFreq);
            this.panel2.Location = new System.Drawing.Point(8, 453);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(739, 23);
            this.panel2.TabIndex = 56;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.Location = new System.Drawing.Point(3, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 18);
            this.label8.TabIndex = 0;
            this.label8.Text = "Frequencies:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCAndVFreq
            // 
            this.lblCAndVFreq.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCAndVFreq.Location = new System.Drawing.Point(372, 3);
            this.lblCAndVFreq.Name = "lblCAndVFreq";
            this.lblCAndVFreq.Size = new System.Drawing.Size(279, 18);
            this.lblCAndVFreq.TabIndex = 0;
            this.lblCAndVFreq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFreq
            // 
            this.lblFreq.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblFreq.Location = new System.Drawing.Point(87, 3);
            this.lblFreq.Name = "lblFreq";
            this.lblFreq.Size = new System.Drawing.Size(279, 18);
            this.lblFreq.TabIndex = 0;
            this.lblFreq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNormal
            // 
            this.btnNormal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNormal.Image = global::PhylogeneticTree.Properties.Resources.config2;
            this.btnNormal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNormal.Location = new System.Drawing.Point(350, 420);
            this.btnNormal.Name = "btnNormal";
            this.btnNormal.Size = new System.Drawing.Size(40, 23);
            this.btnNormal.TabIndex = 55;
            this.btnNormal.Text = "N";
            this.btnNormal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNormal.UseVisualStyleBackColor = true;
            this.btnNormal.Click += new System.EventHandler(this.btnNormal_Click);
            // 
            // btnGetConstants
            // 
            this.btnGetConstants.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGetConstants.Image = global::PhylogeneticTree.Properties.Resources.config2;
            this.btnGetConstants.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetConstants.Location = new System.Drawing.Point(287, 420);
            this.btnGetConstants.Name = "btnGetConstants";
            this.btnGetConstants.Size = new System.Drawing.Size(57, 23);
            this.btnGetConstants.TabIndex = 55;
            this.btnGetConstants.Text = "C && V";
            this.btnGetConstants.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGetConstants.UseVisualStyleBackColor = true;
            this.btnGetConstants.Click += new System.EventHandler(this.btnGetConstants_Click);
            // 
            // btnAbbreviate
            // 
            this.btnAbbreviate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAbbreviate.Image = global::PhylogeneticTree.Properties.Resources.process1;
            this.btnAbbreviate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbbreviate.Location = new System.Drawing.Point(179, 420);
            this.btnAbbreviate.Name = "btnAbbreviate";
            this.btnAbbreviate.Size = new System.Drawing.Size(102, 23);
            this.btnAbbreviate.TabIndex = 55;
            this.btnAbbreviate.Tag = "abb";
            this.btnAbbreviate.Text = "Abbreviate IDs";
            this.btnAbbreviate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAbbreviate.UseVisualStyleBackColor = true;
            this.btnAbbreviate.Click += new System.EventHandler(this.btnAbbreviate_Click);
            // 
            // btnDeleteSelectedSeqs
            // 
            this.btnDeleteSelectedSeqs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteSelectedSeqs.Image = global::PhylogeneticTree.Properties.Resources.delete2;
            this.btnDeleteSelectedSeqs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeleteSelectedSeqs.Location = new System.Drawing.Point(6, 420);
            this.btnDeleteSelectedSeqs.Name = "btnDeleteSelectedSeqs";
            this.btnDeleteSelectedSeqs.Size = new System.Drawing.Size(167, 23);
            this.btnDeleteSelectedSeqs.TabIndex = 55;
            this.btnDeleteSelectedSeqs.Text = "Delete Selected Sequences";
            this.btnDeleteSelectedSeqs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDeleteSelectedSeqs.UseVisualStyleBackColor = true;
            this.btnDeleteSelectedSeqs.Click += new System.EventHandler(this.btnDeleteSelectedSeqs_Click);
            // 
            // chxCheckAll
            // 
            this.chxCheckAll.AutoSize = true;
            this.chxCheckAll.Location = new System.Drawing.Point(8, 49);
            this.chxCheckAll.Name = "chxCheckAll";
            this.chxCheckAll.Size = new System.Drawing.Size(76, 19);
            this.chxCheckAll.TabIndex = 54;
            this.chxCheckAll.Text = "Select All";
            this.chxCheckAll.UseVisualStyleBackColor = true;
            this.chxCheckAll.CheckedChanged += new System.EventHandler(this.chxCheckAll_CheckedChanged);
            // 
            // radGridView1
            // 
            this.radGridView1.AllowUserToAddRows = false;
            this.radGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.radGridView1.Location = new System.Drawing.Point(6, 72);
            this.radGridView1.Name = "radGridView1";
            this.radGridView1.Size = new System.Drawing.Size(741, 342);
            this.radGridView1.TabIndex = 53;
            this.radGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.radGridView1_CellEndEdit);
            this.radGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.radGridView1_CellFormatting);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Lavender;
            this.tabPage2.Controls.Add(this.pnlWaiting);
            this.tabPage2.Controls.Add(this.txtClusters);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(753, 482);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Result";
            // 
            // pnlWaiting
            // 
            this.pnlWaiting.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlWaiting.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlWaiting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWaiting.Controls.Add(this.label5);
            this.pnlWaiting.Controls.Add(this.lblTotal);
            this.pnlWaiting.Controls.Add(this.label4);
            this.pnlWaiting.Controls.Add(this.lblCount);
            this.pnlWaiting.Controls.Add(this.label1);
            this.pnlWaiting.Controls.Add(this.pbWaiting);
            this.pnlWaiting.Location = new System.Drawing.Point(261, 58);
            this.pnlWaiting.Name = "pnlWaiting";
            this.pnlWaiting.Size = new System.Drawing.Size(222, 132);
            this.pnlWaiting.TabIndex = 11;
            this.pnlWaiting.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(56, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 20);
            this.label5.TabIndex = 17;
            this.label5.Text = "Processing...";
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(112, 11);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(35, 18);
            this.lblTotal.TabIndex = 15;
            this.lblTotal.Text = "20";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(103, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(10, 18);
            this.label4.TabIndex = 16;
            this.label4.Text = "/";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.Location = new System.Drawing.Point(63, 11);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(40, 18);
            this.lblCount.TabIndex = 14;
            this.lblCount.Text = "02";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.Location = new System.Drawing.Point(5, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 18);
            this.label1.TabIndex = 6;
            this.label1.Text = "Clustering is being done";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbWaiting
            // 
            this.pbWaiting.Location = new System.Drawing.Point(4, 105);
            this.pbWaiting.Name = "pbWaiting";
            this.pbWaiting.Size = new System.Drawing.Size(212, 20);
            this.pbWaiting.TabIndex = 5;
            this.pbWaiting.Value = 100;
            // 
            // txtClusters
            // 
            this.txtClusters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtClusters.BackColor = System.Drawing.SystemColors.Window;
            this.txtClusters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClusters.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClusters.Location = new System.Drawing.Point(6, 6);
            this.txtClusters.Multiline = true;
            this.txtClusters.Name = "txtClusters";
            this.txtClusters.ReadOnly = true;
            this.txtClusters.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtClusters.Size = new System.Drawing.Size(741, 470);
            this.txtClusters.TabIndex = 8;
            this.txtClusters.WordWrap = false;
            // 
            // alignedTabPage
            // 
            this.alignedTabPage.BackColor = System.Drawing.Color.Lavender;
            this.alignedTabPage.Controls.Add(this.panel5);
            this.alignedTabPage.Controls.Add(this.dgvAlignment);
            this.alignedTabPage.Controls.Add(this.button1);
            this.alignedTabPage.Controls.Add(this.button2);
            this.alignedTabPage.Location = new System.Drawing.Point(4, 24);
            this.alignedTabPage.Name = "alignedTabPage";
            this.alignedTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.alignedTabPage.Size = new System.Drawing.Size(753, 482);
            this.alignedTabPage.TabIndex = 2;
            this.alignedTabPage.Text = "Aligned Sequence";
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.BackColor = System.Drawing.Color.Lavender;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.lblFreqInAlign);
            this.panel5.Location = new System.Drawing.Point(115, 451);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(632, 23);
            this.panel5.TabIndex = 58;
            // 
            // lblFreqInAlign
            // 
            this.lblFreqInAlign.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFreqInAlign.Location = new System.Drawing.Point(2, 76);
            this.lblFreqInAlign.Name = "lblFreqInAlign";
            this.lblFreqInAlign.Size = new System.Drawing.Size(626, 18);
            this.lblFreqInAlign.TabIndex = 0;
            this.lblFreqInAlign.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvAlignment
            // 
            this.dgvAlignment.AllowUserToAddRows = false;
            this.dgvAlignment.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlignment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlignment.Location = new System.Drawing.Point(6, 6);
            this.dgvAlignment.Name = "dgvAlignment";
            this.dgvAlignment.Size = new System.Drawing.Size(741, 439);
            this.dgvAlignment.TabIndex = 54;
            this.dgvAlignment.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAlignment_CellFormatting);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button1.Image = global::PhylogeneticTree.Properties.Resources.config2;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(69, 451);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(40, 23);
            this.button1.TabIndex = 57;
            this.button1.Text = "N";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button2.Image = global::PhylogeneticTree.Properties.Resources.config2;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(6, 451);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(57, 23);
            this.button2.TabIndex = 56;
            this.button2.Text = "C && V";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.Lavender;
            this.tabPage4.Controls.Add(this.panel6);
            this.tabPage4.Controls.Add(this.panel3);
            this.tabPage4.Controls.Add(this.dgvDistanceMatrix);
            this.tabPage4.Location = new System.Drawing.Point(4, 24);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(753, 482);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Tag = "empty";
            this.tabPage4.Text = "Distance Matrix";
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.BackColor = System.Drawing.Color.Lavender;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.txtSD);
            this.panel6.Controls.Add(this.label13);
            this.panel6.Controls.Add(this.txtVariance);
            this.panel6.Controls.Add(this.label12);
            this.panel6.Controls.Add(this.txtMaxValue);
            this.panel6.Controls.Add(this.label11);
            this.panel6.Controls.Add(this.txtMinValue);
            this.panel6.Controls.Add(this.label10);
            this.panel6.Location = new System.Drawing.Point(6, 408);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(741, 68);
            this.panel6.TabIndex = 1;
            // 
            // txtSD
            // 
            this.txtSD.Location = new System.Drawing.Point(251, 29);
            this.txtSD.Name = "txtSD";
            this.txtSD.ReadOnly = true;
            this.txtSD.Size = new System.Drawing.Size(100, 21);
            this.txtSD.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(144, 32);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(114, 15);
            this.label13.TabIndex = 0;
            this.label13.Text = "Standard Deviation:";
            // 
            // txtVariance
            // 
            this.txtVariance.Location = new System.Drawing.Point(251, 3);
            this.txtVariance.Name = "txtVariance";
            this.txtVariance.ReadOnly = true;
            this.txtVariance.Size = new System.Drawing.Size(100, 21);
            this.txtVariance.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(193, 6);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(58, 15);
            this.label12.TabIndex = 0;
            this.label12.Text = "Variance:";
            // 
            // txtMaxValue
            // 
            this.txtMaxValue.Location = new System.Drawing.Point(38, 29);
            this.txtMaxValue.Name = "txtMaxValue";
            this.txtMaxValue.ReadOnly = true;
            this.txtMaxValue.Size = new System.Drawing.Size(100, 21);
            this.txtMaxValue.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 32);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 15);
            this.label11.TabIndex = 0;
            this.label11.Text = "max:";
            // 
            // txtMinValue
            // 
            this.txtMinValue.Location = new System.Drawing.Point(38, 3);
            this.txtMinValue.Name = "txtMinValue";
            this.txtMinValue.ReadOnly = true;
            this.txtMinValue.Size = new System.Drawing.Size(100, 21);
            this.txtMinValue.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 6);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(31, 15);
            this.label10.TabIndex = 0;
            this.label10.Text = "min:";
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.Lavender;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label14);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(6, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(741, 35);
            this.panel3.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label14.Location = new System.Drawing.Point(243, 9);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 15);
            this.label14.TabIndex = 3;
            this.label14.Text = "Inter-Genera: Violet";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(133, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 15);
            this.label7.TabIndex = 3;
            this.label7.Text = "Inter-Species: Red";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(3, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Intra-Species: Green";
            // 
            // dgvDistanceMatrix
            // 
            this.dgvDistanceMatrix.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDistanceMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDistanceMatrix.Location = new System.Drawing.Point(6, 47);
            this.dgvDistanceMatrix.Name = "dgvDistanceMatrix";
            this.dgvDistanceMatrix.Size = new System.Drawing.Size(741, 355);
            this.dgvDistanceMatrix.TabIndex = 0;
            // 
            // tabPage5
            // 
            this.tabPage5.BackColor = System.Drawing.Color.Lavender;
            this.tabPage5.Controls.Add(this.txtInterval);
            this.tabPage5.Controls.Add(this.label15);
            this.tabPage5.Controls.Add(this.dgvSelectedSeqsInGraph);
            this.tabPage5.Controls.Add(this.btnAbbrIDsInGraph);
            this.tabPage5.Controls.Add(this.button3);
            this.tabPage5.Controls.Add(this.btnRefresh);
            this.tabPage5.Controls.Add(this.btnPrint);
            this.tabPage5.Controls.Add(this.panel4);
            this.tabPage5.Controls.Add(this.chart1);
            this.tabPage5.Location = new System.Drawing.Point(4, 24);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(753, 482);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Tag = "empty";
            this.tabPage5.Text = "Graph";
            // 
            // txtInterval
            // 
            this.txtInterval.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtInterval.Location = new System.Drawing.Point(134, 454);
            this.txtInterval.Name = "txtInterval";
            this.txtInterval.Size = new System.Drawing.Size(147, 21);
            this.txtInterval.TabIndex = 61;
            this.txtInterval.Text = "100";
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(83, 457);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(49, 15);
            this.label15.TabIndex = 60;
            this.label15.Text = "Interval:";
            // 
            // dgvSelectedSeqsInGraph
            // 
            this.dgvSelectedSeqsInGraph.AllowUserToAddRows = false;
            this.dgvSelectedSeqsInGraph.AllowUserToDeleteRows = false;
            this.dgvSelectedSeqsInGraph.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSelectedSeqsInGraph.AutoGenerateColumns = false;
            this.dgvSelectedSeqsInGraph.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSelectedSeqsInGraph.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.rOWIDDataGridViewTextBoxColumn,
            this.k2PDISTANCEDataGridViewTextBoxColumn,
            this.seq1,
            this.seq2,
            this.gTYPEDataGridViewTextBoxColumn});
            this.dgvSelectedSeqsInGraph.DataSource = this.pairwisedDNABindingSource;
            this.dgvSelectedSeqsInGraph.Location = new System.Drawing.Point(407, 47);
            this.dgvSelectedSeqsInGraph.Name = "dgvSelectedSeqsInGraph";
            this.dgvSelectedSeqsInGraph.Size = new System.Drawing.Size(340, 396);
            this.dgvSelectedSeqsInGraph.TabIndex = 59;
            this.dgvSelectedSeqsInGraph.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // rOWIDDataGridViewTextBoxColumn
            // 
            this.rOWIDDataGridViewTextBoxColumn.DataPropertyName = "ROW_ID";
            this.rOWIDDataGridViewTextBoxColumn.HeaderText = "#";
            this.rOWIDDataGridViewTextBoxColumn.Name = "rOWIDDataGridViewTextBoxColumn";
            this.rOWIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.rOWIDDataGridViewTextBoxColumn.Width = 40;
            // 
            // k2PDISTANCEDataGridViewTextBoxColumn
            // 
            this.k2PDISTANCEDataGridViewTextBoxColumn.DataPropertyName = "K2P_DISTANCE";
            this.k2PDISTANCEDataGridViewTextBoxColumn.HeaderText = "distance";
            this.k2PDISTANCEDataGridViewTextBoxColumn.Name = "k2PDISTANCEDataGridViewTextBoxColumn";
            this.k2PDISTANCEDataGridViewTextBoxColumn.ReadOnly = true;
            this.k2PDISTANCEDataGridViewTextBoxColumn.Width = 80;
            // 
            // seq1
            // 
            this.seq1.DataPropertyName = "SEQ_1_ID";
            this.seq1.HeaderText = "seq1";
            this.seq1.Name = "seq1";
            this.seq1.ReadOnly = true;
            this.seq1.Width = 80;
            // 
            // seq2
            // 
            this.seq2.DataPropertyName = "SEQ_2_ID";
            this.seq2.HeaderText = "seq2";
            this.seq2.Name = "seq2";
            this.seq2.ReadOnly = true;
            this.seq2.Width = 80;
            // 
            // gTYPEDataGridViewTextBoxColumn
            // 
            this.gTYPEDataGridViewTextBoxColumn.DataPropertyName = "G_TYPE";
            this.gTYPEDataGridViewTextBoxColumn.HeaderText = "G_TYPE";
            this.gTYPEDataGridViewTextBoxColumn.Name = "gTYPEDataGridViewTextBoxColumn";
            this.gTYPEDataGridViewTextBoxColumn.ReadOnly = true;
            this.gTYPEDataGridViewTextBoxColumn.Visible = false;
            // 
            // pairwisedDNABindingSource
            // 
            this.pairwisedDNABindingSource.DataSource = typeof(PhylogeneticTree.pairwisedDNA);
            // 
            // btnAbbrIDsInGraph
            // 
            this.btnAbbrIDsInGraph.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAbbrIDsInGraph.Image = global::PhylogeneticTree.Properties.Resources.process1;
            this.btnAbbrIDsInGraph.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbbrIDsInGraph.Location = new System.Drawing.Point(453, 449);
            this.btnAbbrIDsInGraph.Name = "btnAbbrIDsInGraph";
            this.btnAbbrIDsInGraph.Size = new System.Drawing.Size(106, 29);
            this.btnAbbrIDsInGraph.TabIndex = 58;
            this.btnAbbrIDsInGraph.Tag = "abb";
            this.btnAbbrIDsInGraph.Text = "Abbreviate IDs";
            this.btnAbbrIDsInGraph.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAbbrIDsInGraph.UseVisualStyleBackColor = true;
            this.btnAbbrIDsInGraph.Visible = false;
            this.btnAbbrIDsInGraph.Click += new System.EventHandler(this.btnAbbrIDsInGraph_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Image = global::PhylogeneticTree.Properties.Resources.save1;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(370, 449);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(77, 29);
            this.button3.TabIndex = 58;
            this.button3.Text = "save";
            this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.Image = global::PhylogeneticTree.Properties.Resources.refresh3;
            this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.Location = new System.Drawing.Point(287, 449);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(77, 29);
            this.btnRefresh.TabIndex = 58;
            this.btnRefresh.Text = "refresh";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrint.Image = global::PhylogeneticTree.Properties.Resources.print1;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrint.Location = new System.Drawing.Point(13, 449);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(64, 29);
            this.btnPrint.TabIndex = 58;
            this.btnPrint.Text = "print";
            this.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.Lavender;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.cmxGraphType);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Location = new System.Drawing.Point(6, 6);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(741, 35);
            this.panel4.TabIndex = 2;
            // 
            // cmxGraphType
            // 
            this.cmxGraphType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmxGraphType.FormattingEnabled = true;
            this.cmxGraphType.Items.AddRange(new object[] {
            "Line",
            "Column",
            "Dotted"});
            this.cmxGraphType.Location = new System.Drawing.Point(76, 8);
            this.cmxGraphType.Name = "cmxGraphType";
            this.cmxGraphType.Size = new System.Drawing.Size(125, 23);
            this.cmxGraphType.TabIndex = 4;
            this.cmxGraphType.SelectedIndexChanged += new System.EventHandler(this.cmxGraphType_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(3, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 15);
            this.label9.TabIndex = 3;
            this.label9.Text = "Graph type:";
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(6, 46);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(395, 397);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            this.chart1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseClick);
            this.chart1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseMove);
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.BackColor = System.Drawing.Color.Lavender;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(25, 25);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpenCollection,
            this.btnSaveCollection,
            this.toolStripSeparator2,
            this.toolStripButtonRun,
            this.toolStripButtonStop,
            this.toolStripSeparator3,
            this.btnAlign,
            this.btnCreateDistanceMAtrix,
            this.toolStripSeparator4,
            this.toolStripButtonSettings,
            this.toolStripButtonHelp});
            this.toolStrip1.Location = new System.Drawing.Point(116, 9);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(649, 30);
            this.toolStrip1.Stretch = true;
            this.toolStrip1.TabIndex = 22;
            // 
            // btnOpenCollection
            // 
            this.btnOpenCollection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnOpenCollection.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openDatasetToolStripMenuItem,
            this.importDatasetToCurrentOneToolStripMenuItem});
            this.btnOpenCollection.Image = global::PhylogeneticTree.Properties.Resources.add;
            this.btnOpenCollection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnOpenCollection.Name = "btnOpenCollection";
            this.btnOpenCollection.Size = new System.Drawing.Size(41, 27);
            this.btnOpenCollection.Text = "open DataSet";
            this.btnOpenCollection.ToolTipText = "Open datadet";
            this.btnOpenCollection.ButtonClick += new System.EventHandler(this.btnOpenCollection_ButtonClick);
            // 
            // openDatasetToolStripMenuItem
            // 
            this.openDatasetToolStripMenuItem.Name = "openDatasetToolStripMenuItem";
            this.openDatasetToolStripMenuItem.Size = new System.Drawing.Size(255, 22);
            this.openDatasetToolStripMenuItem.Text = "&Open dataset";
            this.openDatasetToolStripMenuItem.Click += new System.EventHandler(this.openDatasetToolStripMenuItem_Click);
            // 
            // importDatasetToCurrentOneToolStripMenuItem
            // 
            this.importDatasetToCurrentOneToolStripMenuItem.Name = "importDatasetToCurrentOneToolStripMenuItem";
            this.importDatasetToCurrentOneToolStripMenuItem.Size = new System.Drawing.Size(255, 22);
            this.importDatasetToCurrentOneToolStripMenuItem.Text = "&Append dataset to the current one";
            this.importDatasetToCurrentOneToolStripMenuItem.Click += new System.EventHandler(this.importDatasetToCurrentOneToolStripMenuItem_Click);
            // 
            // btnSaveCollection
            // 
            this.btnSaveCollection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnSaveCollection.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveDatasetToolStripMenuItem,
            this.saveTreeAsPdfFileToolStripMenuItem});
            this.btnSaveCollection.Image = global::PhylogeneticTree.Properties.Resources.save1;
            this.btnSaveCollection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveCollection.Name = "btnSaveCollection";
            this.btnSaveCollection.Size = new System.Drawing.Size(41, 27);
            this.btnSaveCollection.Text = "Save DataSet";
            this.btnSaveCollection.ToolTipText = "Save dataSet";
            this.btnSaveCollection.ButtonClick += new System.EventHandler(this.btnSaveCollection_ButtonClick);
            // 
            // saveDatasetToolStripMenuItem
            // 
            this.saveDatasetToolStripMenuItem.Name = "saveDatasetToolStripMenuItem";
            this.saveDatasetToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.saveDatasetToolStripMenuItem.Text = "&Save Dataset";
            this.saveDatasetToolStripMenuItem.Click += new System.EventHandler(this.saveDatasetToolStripMenuItem_Click);
            // 
            // saveTreeAsPdfFileToolStripMenuItem
            // 
            this.saveTreeAsPdfFileToolStripMenuItem.Name = "saveTreeAsPdfFileToolStripMenuItem";
            this.saveTreeAsPdfFileToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.saveTreeAsPdfFileToolStripMenuItem.Text = "Save &Tree as pdf file";
            this.saveTreeAsPdfFileToolStripMenuItem.Click += new System.EventHandler(this.saveTreeAsPdfFileToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 30);
            // 
            // toolStripButtonRun
            // 
            this.toolStripButtonRun.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonRun.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonRun.Image")));
            this.toolStripButtonRun.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRun.Name = "toolStripButtonRun";
            this.toolStripButtonRun.Size = new System.Drawing.Size(29, 27);
            this.toolStripButtonRun.Text = "Run";
            this.toolStripButtonRun.Click += new System.EventHandler(this.toolStripButtonRun_Click);
            // 
            // toolStripButtonStop
            // 
            this.toolStripButtonStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonStop.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonStop.Image")));
            this.toolStripButtonStop.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonStop.Name = "toolStripButtonStop";
            this.toolStripButtonStop.Size = new System.Drawing.Size(29, 27);
            this.toolStripButtonStop.Text = "Stop";
            this.toolStripButtonStop.Visible = false;
            this.toolStripButtonStop.Click += new System.EventHandler(this.toolStripButtonStop_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 30);
            // 
            // btnAlign
            // 
            this.btnAlign.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnAlign.Image = global::PhylogeneticTree.Properties.Resources.category2;
            this.btnAlign.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAlign.Name = "btnAlign";
            this.btnAlign.Size = new System.Drawing.Size(29, 27);
            this.btnAlign.Text = "toolStripButton1";
            this.btnAlign.ToolTipText = "Align Selected Sequence";
            this.btnAlign.Click += new System.EventHandler(this.btnAlign_Click);
            // 
            // btnCreateDistanceMAtrix
            // 
            this.btnCreateDistanceMAtrix.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnCreateDistanceMAtrix.Image = global::PhylogeneticTree.Properties.Resources.log2;
            this.btnCreateDistanceMAtrix.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCreateDistanceMAtrix.Name = "btnCreateDistanceMAtrix";
            this.btnCreateDistanceMAtrix.Size = new System.Drawing.Size(29, 27);
            this.btnCreateDistanceMAtrix.Click += new System.EventHandler(this.btnCreateDistanceMatrix_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 30);
            // 
            // toolStripButtonSettings
            // 
            this.toolStripButtonSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonSettings.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonSettings.Image")));
            this.toolStripButtonSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonSettings.Name = "toolStripButtonSettings";
            this.toolStripButtonSettings.Size = new System.Drawing.Size(29, 27);
            this.toolStripButtonSettings.Text = "Settings";
            this.toolStripButtonSettings.Click += new System.EventHandler(this.toolStripButtonSettings_Click);
            // 
            // toolStripButtonHelp
            // 
            this.toolStripButtonHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonHelp.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonHelp.Image")));
            this.toolStripButtonHelp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonHelp.Name = "toolStripButtonHelp";
            this.toolStripButtonHelp.Size = new System.Drawing.Size(29, 27);
            this.toolStripButtonHelp.Text = "Help";
            this.toolStripButtonHelp.Click += new System.EventHandler(this.toolStripButtonHelp_Click);
            // 
            // timer2
            // 
            this.timer2.Interval = 2;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1356551761_information_32;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.aboutToolStripMenuItem.Text = "About";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1356551857_monotone_cog_settings_gear;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Image = global::PhylogeneticTree.Properties.Resources._1356551545_help;
            this.helpToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.tabControl1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Opacity = 0D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "σ-Clustering (Sigma-Clustering ver 1.0)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.pnlWaiting.ResumeLayout(false);
            this.pnlWaiting.PerformLayout();
            this.alignedTabPage.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlignment)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistanceMatrix)).EndInit();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectedSeqsInGraph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pairwisedDNABindingSource)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtDatasetPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtClusters;
        public System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel pnlWaiting;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ProgressBar pbWaiting;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonRun;
        private System.Windows.Forms.ToolStripButton toolStripButtonStop;
        private System.Windows.Forms.ToolStripButton toolStripButtonHelp;
        private System.Windows.Forms.ToolStripButton toolStripButtonSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem checkUpdateToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem viewMyWebsiteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewMyWebsiteToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sendMeEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.DataGridView radGridView1;
        private System.Windows.Forms.TabPage alignedTabPage;
        private System.Windows.Forms.DataGridView dgvAlignment;
        private System.Windows.Forms.ToolStripButton btnAlign;
        private System.Windows.Forms.CheckBox chxCheckAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSplitButton btnSaveCollection;
        private System.Windows.Forms.ToolStripMenuItem saveDatasetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveTreeAsPdfFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripSplitButton btnOpenCollection;
        private System.Windows.Forms.ToolStripMenuItem openDatasetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importDatasetToCurrentOneToolStripMenuItem;
        private System.Windows.Forms.Button btnDeleteSelectedSeqs;
        private System.Windows.Forms.Button btnAbbreviate;
        private System.Windows.Forms.Button btnGetConstants;
        private System.Windows.Forms.Button btnNormal;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblFreq;
        private System.Windows.Forms.ToolStripButton btnCreateDistanceMAtrix;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dgvDistanceMatrix;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ComboBox cmxGraphType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblFreqInAlign;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblCAndVFreq;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtSD;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtVariance;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtMaxValue;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtMinValue;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.DataGridView dgvSelectedSeqsInGraph;
        private System.Windows.Forms.BindingSource pairwisedDNABindingSource;
        private System.Windows.Forms.TextBox txtInterval;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnAbbrIDsInGraph;
        private System.Windows.Forms.DataGridViewTextBoxColumn rOWIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn k2PDISTANCEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn seq1;
        private System.Windows.Forms.DataGridViewTextBoxColumn seq2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gTYPEDataGridViewTextBoxColumn;
        private System.Windows.Forms.ToolStripMenuItem AddToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendCommentToolStripMenuItem;
    }
    
}

