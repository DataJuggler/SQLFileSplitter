namespace SQLFileSplitter
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            SplitFilesButton = new DataJuggler.Win.Controls.Button();
            SQLFileSelector = new DataJuggler.Win.Controls.LabelTextBoxBrowserControl();
            OutputFolderSelector = new DataJuggler.Win.Controls.LabelTextBoxBrowserControl();
            SplitNumberControl = new DataJuggler.Win.Controls.LabelTextBoxControl();
            SuspendLayout();
            // 
            // SplitFilesButton
            // 
            SplitFilesButton.BackColor = Color.Transparent;
            SplitFilesButton.ButtonText = "Split File";
            SplitFilesButton.FlatStyle = FlatStyle.Flat;
            SplitFilesButton.ForeColor = Color.LemonChiffon;
            SplitFilesButton.Location = new Point(490, 191);
            SplitFilesButton.Margin = new Padding(5);
            SplitFilesButton.Name = "SplitFilesButton";
            SplitFilesButton.Size = new Size(133, 39);
            SplitFilesButton.TabIndex = 0;
            SplitFilesButton.Theme = DataJuggler.Win.Controls.Enumerations.ThemeEnum.Dark;
            SplitFilesButton.UseMnemonic = true;
            SplitFilesButton.Click += SplitFilesButton_Click;
            // 
            // SQLFileSelector
            // 
            SQLFileSelector.BackColor = Color.Transparent;
            SQLFileSelector.BrowseType = DataJuggler.Win.Controls.Enumerations.BrowseTypeEnum.File;
            SQLFileSelector.ButtonColor = Color.LemonChiffon;
            SQLFileSelector.ButtonImage = (Image)resources.GetObject("SQLFileSelector.ButtonImage");
            SQLFileSelector.ButtonWidth = 48;
            SQLFileSelector.DarkMode = false;
            SQLFileSelector.DisabledLabelColor = Color.Empty;
            SQLFileSelector.Editable = true;
            SQLFileSelector.EnabledLabelColor = Color.Empty;
            SQLFileSelector.Filter = null;
            SQLFileSelector.Font = new Font("Calibri", 12F);
            SQLFileSelector.HideBrowseButton = false;
            SQLFileSelector.LabelBottomMargin = 0;
            SQLFileSelector.LabelColor = Color.LemonChiffon;
            SQLFileSelector.LabelFont = new Font("Calibri", 16F, FontStyle.Bold);
            SQLFileSelector.LabelText = "SQL File:";
            SQLFileSelector.LabelTopMargin = 0;
            SQLFileSelector.LabelWidth = 160;
            SQLFileSelector.Location = new Point(12, 20);
            SQLFileSelector.Name = "SQLFileSelector";
            SQLFileSelector.OnTextChangedListener = null;
            SQLFileSelector.OpenCallback = null;
            SQLFileSelector.ScrollBars = ScrollBars.None;
            SQLFileSelector.SelectedPath = null;
            SQLFileSelector.Size = new Size(611, 32);
            SQLFileSelector.StartPath = null;
            SQLFileSelector.TabIndex = 1;
            SQLFileSelector.TextBoxBottomMargin = 0;
            SQLFileSelector.TextBoxDisabledColor = Color.Empty;
            SQLFileSelector.TextBoxEditableColor = Color.Empty;
            SQLFileSelector.TextBoxFont = new Font("Calibri", 16F);
            SQLFileSelector.TextBoxTopMargin = 0;
            SQLFileSelector.Theme = DataJuggler.Win.Controls.Enumerations.ThemeEnum.Dark;
            // 
            // OutputFolderSelector
            // 
            OutputFolderSelector.BackColor = Color.Transparent;
            OutputFolderSelector.BrowseType = DataJuggler.Win.Controls.Enumerations.BrowseTypeEnum.Folder;
            OutputFolderSelector.ButtonColor = Color.LemonChiffon;
            OutputFolderSelector.ButtonImage = (Image)resources.GetObject("OutputFolderSelector.ButtonImage");
            OutputFolderSelector.ButtonWidth = 48;
            OutputFolderSelector.DarkMode = false;
            OutputFolderSelector.DisabledLabelColor = Color.Empty;
            OutputFolderSelector.Editable = true;
            OutputFolderSelector.EnabledLabelColor = Color.Empty;
            OutputFolderSelector.Filter = null;
            OutputFolderSelector.Font = new Font("Calibri", 12F);
            OutputFolderSelector.HideBrowseButton = false;
            OutputFolderSelector.LabelBottomMargin = 0;
            OutputFolderSelector.LabelColor = Color.LemonChiffon;
            OutputFolderSelector.LabelFont = new Font("Calibri", 16F, FontStyle.Bold);
            OutputFolderSelector.LabelText = "Output Folder:";
            OutputFolderSelector.LabelTopMargin = 0;
            OutputFolderSelector.LabelWidth = 160;
            OutputFolderSelector.Location = new Point(12, 73);
            OutputFolderSelector.Name = "OutputFolderSelector";
            OutputFolderSelector.OnTextChangedListener = null;
            OutputFolderSelector.OpenCallback = null;
            OutputFolderSelector.ScrollBars = ScrollBars.None;
            OutputFolderSelector.SelectedPath = null;
            OutputFolderSelector.Size = new Size(611, 32);
            OutputFolderSelector.StartPath = null;
            OutputFolderSelector.TabIndex = 2;
            OutputFolderSelector.TextBoxBottomMargin = 0;
            OutputFolderSelector.TextBoxDisabledColor = Color.Empty;
            OutputFolderSelector.TextBoxEditableColor = Color.Empty;
            OutputFolderSelector.TextBoxFont = new Font("Calibri", 16F);
            OutputFolderSelector.TextBoxTopMargin = 0;
            OutputFolderSelector.Theme = DataJuggler.Win.Controls.Enumerations.ThemeEnum.Dark;
            // 
            // SplitNumberControl
            // 
            SplitNumberControl.BackColor = Color.Transparent;
            SplitNumberControl.BottomMargin = 0;
            SplitNumberControl.Editable = true;
            SplitNumberControl.Encrypted = false;
            SplitNumberControl.Font = new Font("Calibri", 12F, FontStyle.Bold);
            SplitNumberControl.Inititialized = true;
            SplitNumberControl.LabelBottomMargin = 0;
            SplitNumberControl.LabelColor = Color.LemonChiffon;
            SplitNumberControl.LabelFont = new Font("Calibri", 16F, FontStyle.Bold);
            SplitNumberControl.LabelText = "Split Every:";
            SplitNumberControl.LabelTopMargin = 0;
            SplitNumberControl.LabelWidth = 160;
            SplitNumberControl.Location = new Point(12, 126);
            SplitNumberControl.MultiLine = false;
            SplitNumberControl.Name = "SplitNumberControl";
            SplitNumberControl.OnTextChangedListener = null;
            SplitNumberControl.PasswordMode = false;
            SplitNumberControl.ScrollBars = ScrollBars.None;
            SplitNumberControl.Size = new Size(271, 32);
            SplitNumberControl.TabIndex = 3;
            SplitNumberControl.TextBoxBottomMargin = 0;
            SplitNumberControl.TextBoxDisabledColor = Color.LightGray;
            SplitNumberControl.TextBoxEditableColor = Color.White;
            SplitNumberControl.TextBoxFont = new Font("Calibri", 16F);
            SplitNumberControl.TextBoxTopMargin = 0;
            SplitNumberControl.Theme = DataJuggler.Win.Controls.Enumerations.ThemeEnum.Dark;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Black;
            ClientSize = new Size(661, 253);
            Controls.Add(SplitNumberControl);
            Controls.Add(OutputFolderSelector);
            Controls.Add(SQLFileSelector);
            Controls.Add(SplitFilesButton);
            Font = new Font("Calibri", 16F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SQL File Splitter";
            ResumeLayout(false);
        }

        #endregion

        private DataJuggler.Win.Controls.Button SplitFilesButton;
        private DataJuggler.Win.Controls.LabelTextBoxBrowserControl SQLFileSelector;
        private DataJuggler.Win.Controls.LabelTextBoxBrowserControl OutputFolderSelector;
        private DataJuggler.Win.Controls.LabelTextBoxControl SplitNumberControl;
    }
}