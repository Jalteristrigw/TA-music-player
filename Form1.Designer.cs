namespace music_player
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            buttonPlay = new Button();
            buttonPause = new Button();
            buttonStop = new Button();
            buttonOpen = new Button();
            label1 = new Label();
            labelTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            trackBar1 = new TrackBar();
            trackBarVolume = new TrackBar();
            panelEq = new Panel();
            contextMenuStrip1 = new ContextMenuStrip(components);
            bandToolStripMenuItem = new ToolStripMenuItem();
            bandToolStripMenuItem1 = new ToolStripMenuItem();
            bandToolStripMenuItem2 = new ToolStripMenuItem();
            comboBoxMode = new ComboBox();
            listBoxSongs = new ListBox();
            contextMenuSongs = new ContextMenuStrip(components);
            playToolStripMenuItem = new ToolStripMenuItem();
            loopToolStripMenuItem = new ToolStripMenuItem();
            buttonLoop = new Button();
            labelMeta = new Label();
            buttonEQ = new Button();
            comboBoxPreset = new ComboBox();
            buttonLockPreset = new Button();
            buttonAdaptive = new Button();
            panelRight = new Panel();
            labelAction = new Label();
            labelTrebleVal = new Label();
            progressTreble = new ProgressBar();
            label4 = new Label();
            labelMidVal = new Label();
            progressMid = new ProgressBar();
            label3 = new Label();
            labelBassVal = new Label();
            progressBass = new ProgressBar();
            label2 = new Label();
            labelContext = new Label();
            labelAlbum = new Label();
            labelArtist = new Label();
            labelTitle = new Label();
            pictureBoxCover = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).BeginInit();
            contextMenuStrip1.SuspendLayout();
            contextMenuSongs.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            SuspendLayout();
            // 
            // buttonPlay
            // 
            buttonPlay.Location = new Point(253, 13);
            buttonPlay.Margin = new Padding(3, 2, 3, 2);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(82, 22);
            buttonPlay.TabIndex = 0;
            buttonPlay.Text = "play";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonPause
            // 
            buttonPause.Location = new Point(340, 13);
            buttonPause.Margin = new Padding(3, 2, 3, 2);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(82, 22);
            buttonPause.TabIndex = 1;
            buttonPause.Text = "pause";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += buttonPause_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(428, 13);
            buttonStop.Margin = new Padding(3, 2, 3, 2);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(82, 22);
            buttonStop.TabIndex = 2;
            buttonStop.Text = "stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonOpen
            // 
            buttonOpen.Location = new Point(14, 13);
            buttonOpen.Margin = new Padding(3, 2, 3, 2);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(96, 22);
            buttonOpen.TabIndex = 3;
            buttonOpen.Text = "open folder";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(168, 52);
            label1.Name = "label1";
            label1.Size = new Size(12, 15);
            label1.TabIndex = 4;
            label1.Text = "-";
            label1.Click += label1_Click;
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Location = new Point(523, 80);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(72, 15);
            labelTime.TabIndex = 5;
            labelTime.Text = "00:00 / 00:00";
            labelTime.Click += label2_Click;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(10, 80);
            trackBar1.Margin = new Padding(3, 2, 3, 2);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(508, 45);
            trackBar1.TabIndex = 6;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // trackBarVolume
            // 
            trackBarVolume.Location = new Point(609, 14);
            trackBarVolume.Margin = new Padding(3, 2, 3, 2);
            trackBarVolume.Maximum = 100;
            trackBarVolume.Name = "trackBarVolume";
            trackBarVolume.Size = new Size(268, 45);
            trackBarVolume.TabIndex = 7;
            trackBarVolume.Value = 50;
            trackBarVolume.Scroll += trackBarVolume_Scroll;
            // 
            // panelEq
            // 
            panelEq.Location = new Point(14, 482);
            panelEq.Margin = new Padding(3, 2, 3, 2);
            panelEq.Name = "panelEq";
            panelEq.Size = new Size(584, 131);
            panelEq.TabIndex = 8;
            panelEq.Paint += panelEq_Paint;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { bandToolStripMenuItem, bandToolStripMenuItem1, bandToolStripMenuItem2 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(117, 70);
            // 
            // bandToolStripMenuItem
            // 
            bandToolStripMenuItem.Name = "bandToolStripMenuItem";
            bandToolStripMenuItem.Size = new Size(116, 22);
            bandToolStripMenuItem.Text = "3 Band";
            bandToolStripMenuItem.Click += band3ToolStripMenuItem_Click;
            // 
            // bandToolStripMenuItem1
            // 
            bandToolStripMenuItem1.Name = "bandToolStripMenuItem1";
            bandToolStripMenuItem1.Size = new Size(116, 22);
            bandToolStripMenuItem1.Text = "5 Band";
            bandToolStripMenuItem1.Click += band5ToolStripMenuItem_Click;
            // 
            // bandToolStripMenuItem2
            // 
            bandToolStripMenuItem2.Name = "bandToolStripMenuItem2";
            bandToolStripMenuItem2.Size = new Size(116, 22);
            bandToolStripMenuItem2.Text = "10 Band";
            bandToolStripMenuItem2.Click += band10ToolStripMenuItem_Click;
            // 
            // comboBoxMode
            // 
            comboBoxMode.FormattingEnabled = true;
            comboBoxMode.Items.AddRange(new object[] { "Shared", "Exclusive" });
            comboBoxMode.Location = new Point(116, 14);
            comboBoxMode.Margin = new Padding(3, 2, 3, 2);
            comboBoxMode.Name = "comboBoxMode";
            comboBoxMode.Size = new Size(133, 23);
            comboBoxMode.TabIndex = 9;
            comboBoxMode.SelectedIndexChanged += comboBoxMode_SelectedIndexChanged;
            // 
            // listBoxSongs
            // 
            listBoxSongs.AllowDrop = true;
            listBoxSongs.ContextMenuStrip = contextMenuSongs;
            listBoxSongs.FormattingEnabled = true;
            listBoxSongs.Location = new Point(14, 112);
            listBoxSongs.Margin = new Padding(3, 2, 3, 2);
            listBoxSongs.Name = "listBoxSongs";
            listBoxSongs.Size = new Size(584, 334);
            listBoxSongs.TabIndex = 10;
            listBoxSongs.SelectedIndexChanged += listBoxSongs_SelectedIndexChanged;
            listBoxSongs.DragDrop += listBoxSongs_DragDrop;
            listBoxSongs.DragEnter += listBoxSongs_DragEnter;
            listBoxSongs.DoubleClick += listBoxSongs_DoubleClick;
            // 
            // contextMenuSongs
            // 
            contextMenuSongs.ImageScalingSize = new Size(20, 20);
            contextMenuSongs.Items.AddRange(new ToolStripItem[] { playToolStripMenuItem, loopToolStripMenuItem });
            contextMenuSongs.Name = "contextMenuSongs";
            contextMenuSongs.Size = new Size(102, 48);
            contextMenuSongs.MouseDown += contextMenuSongs_MouseDown;
            // 
            // playToolStripMenuItem
            // 
            playToolStripMenuItem.Name = "playToolStripMenuItem";
            playToolStripMenuItem.Size = new Size(101, 22);
            playToolStripMenuItem.Text = "Play";
            playToolStripMenuItem.Click += playToolStripMenuItem_Click;
            // 
            // loopToolStripMenuItem
            // 
            loopToolStripMenuItem.Name = "loopToolStripMenuItem";
            loopToolStripMenuItem.Size = new Size(101, 22);
            loopToolStripMenuItem.Text = "Loop";
            loopToolStripMenuItem.Click += loopToolStripMenuItem_Click;
            // 
            // buttonLoop
            // 
            buttonLoop.Location = new Point(515, 13);
            buttonLoop.Margin = new Padding(3, 2, 3, 2);
            buttonLoop.Name = "buttonLoop";
            buttonLoop.Size = new Size(82, 22);
            buttonLoop.TabIndex = 11;
            buttonLoop.Text = "Loop : ON";
            buttonLoop.UseVisualStyleBackColor = true;
            buttonLoop.Click += buttonLoop_Click;
            // 
            // labelMeta
            // 
            labelMeta.AutoSize = true;
            labelMeta.Location = new Point(14, 652);
            labelMeta.Name = "labelMeta";
            labelMeta.Size = new Size(12, 15);
            labelMeta.TabIndex = 12;
            labelMeta.Text = "-";
            // 
            // buttonEQ
            // 
            buttonEQ.Location = new Point(20, 458);
            buttonEQ.Margin = new Padding(2);
            buttonEQ.Name = "buttonEQ";
            buttonEQ.Size = new Size(79, 20);
            buttonEQ.TabIndex = 0;
            buttonEQ.Text = "EQ: ON";
            buttonEQ.UseVisualStyleBackColor = true;
            buttonEQ.Click += buttonEQ_Click;
            // 
            // comboBoxPreset
            // 
            comboBoxPreset.FormattingEnabled = true;
            comboBoxPreset.Location = new Point(103, 458);
            comboBoxPreset.Margin = new Padding(2);
            comboBoxPreset.Name = "comboBoxPreset";
            comboBoxPreset.Size = new Size(128, 23);
            comboBoxPreset.TabIndex = 13;
            comboBoxPreset.SelectedIndexChanged += comboBoxPreset_SelectedIndexChanged;
            // 
            // buttonLockPreset
            // 
            buttonLockPreset.Location = new Point(234, 458);
            buttonLockPreset.Margin = new Padding(2);
            buttonLockPreset.Name = "buttonLockPreset";
            buttonLockPreset.Size = new Size(79, 20);
            buttonLockPreset.TabIndex = 14;
            buttonLockPreset.Text = "Lock: OFF";
            buttonLockPreset.UseVisualStyleBackColor = true;
            buttonLockPreset.Click += buttonLockPreset_Click;
            // 
            // buttonAdaptive
            // 
            buttonAdaptive.Location = new Point(318, 456);
            buttonAdaptive.Margin = new Padding(3, 2, 3, 2);
            buttonAdaptive.Name = "buttonAdaptive";
            buttonAdaptive.Size = new Size(105, 22);
            buttonAdaptive.TabIndex = 15;
            buttonAdaptive.Text = "Adaptive: OFF";
            buttonAdaptive.UseVisualStyleBackColor = true;
            buttonAdaptive.Click += buttonAdaptive_Click;
            // 
            // panelRight
            // 
            panelRight.BorderStyle = BorderStyle.FixedSingle;
            panelRight.Controls.Add(labelAction);
            panelRight.Controls.Add(labelTrebleVal);
            panelRight.Controls.Add(progressTreble);
            panelRight.Controls.Add(label4);
            panelRight.Controls.Add(labelMidVal);
            panelRight.Controls.Add(progressMid);
            panelRight.Controls.Add(label3);
            panelRight.Controls.Add(labelBassVal);
            panelRight.Controls.Add(progressBass);
            panelRight.Controls.Add(label2);
            panelRight.Controls.Add(labelContext);
            panelRight.Controls.Add(labelAlbum);
            panelRight.Controls.Add(labelArtist);
            panelRight.Controls.Add(labelTitle);
            panelRight.Controls.Add(pictureBoxCover);
            panelRight.Location = new Point(619, 112);
            panelRight.Margin = new Padding(3, 2, 3, 2);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(258, 334);
            panelRight.TabIndex = 16;
            // 
            // labelAction
            // 
            labelAction.Location = new Point(12, 310);
            labelAction.Name = "labelAction";
            labelAction.Size = new Size(234, 15);
            labelAction.TabIndex = 14;
            labelAction.Text = "B:STAY | M:STAY | T:STAY";
            labelAction.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTrebleVal
            // 
            labelTrebleVal.ContextMenuStrip = contextMenuSongs;
            labelTrebleVal.Location = new Point(210, 291);
            labelTrebleVal.Name = "labelTrebleVal";
            labelTrebleVal.Size = new Size(35, 12);
            labelTrebleVal.TabIndex = 13;
            labelTrebleVal.Text = "0.00";
            // 
            // progressTreble
            // 
            progressTreble.Location = new Point(51, 291);
            progressTreble.Margin = new Padding(3, 2, 3, 2);
            progressTreble.Name = "progressTreble";
            progressTreble.Size = new Size(153, 12);
            progressTreble.TabIndex = 12;
            // 
            // label4
            // 
            label4.Location = new Point(12, 291);
            label4.Name = "label4";
            label4.Size = new Size(35, 12);
            label4.TabIndex = 11;
            label4.Text = "Tre";
            // 
            // labelMidVal
            // 
            labelMidVal.Location = new Point(210, 273);
            labelMidVal.Name = "labelMidVal";
            labelMidVal.Size = new Size(35, 12);
            labelMidVal.TabIndex = 10;
            labelMidVal.Text = "0.00";
            // 
            // progressMid
            // 
            progressMid.Location = new Point(51, 273);
            progressMid.Margin = new Padding(3, 2, 3, 2);
            progressMid.Name = "progressMid";
            progressMid.Size = new Size(153, 12);
            progressMid.TabIndex = 9;
            // 
            // label3
            // 
            label3.Location = new Point(12, 273);
            label3.Name = "label3";
            label3.Size = new Size(35, 12);
            label3.TabIndex = 8;
            label3.Text = "Mid";
            // 
            // labelBassVal
            // 
            labelBassVal.Location = new Point(210, 255);
            labelBassVal.Name = "labelBassVal";
            labelBassVal.Size = new Size(35, 12);
            labelBassVal.TabIndex = 7;
            labelBassVal.Text = "0.00";
            // 
            // progressBass
            // 
            progressBass.Location = new Point(51, 255);
            progressBass.Margin = new Padding(3, 2, 3, 2);
            progressBass.Name = "progressBass";
            progressBass.Size = new Size(153, 12);
            progressBass.TabIndex = 6;
            // 
            // label2
            // 
            label2.Location = new Point(12, 255);
            label2.Name = "label2";
            label2.Size = new Size(35, 12);
            label2.TabIndex = 5;
            label2.Text = "Bass";
            // 
            // labelContext
            // 
            labelContext.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelContext.Location = new Point(12, 231);
            labelContext.Name = "labelContext";
            labelContext.Size = new Size(234, 18);
            labelContext.TabIndex = 4;
            labelContext.Text = "-";
            labelContext.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelAlbum
            // 
            labelAlbum.Location = new Point(12, 208);
            labelAlbum.Name = "labelAlbum";
            labelAlbum.Size = new Size(192, 15);
            labelAlbum.TabIndex = 3;
            labelAlbum.Text = "-";
            // 
            // labelArtist
            // 
            labelArtist.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelArtist.Location = new Point(12, 194);
            labelArtist.Name = "labelArtist";
            labelArtist.Size = new Size(192, 15);
            labelArtist.TabIndex = 2;
            labelArtist.Text = "-";
            // 
            // labelTitle
            // 
            labelTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(12, 178);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(192, 15);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "-";
            labelTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pictureBoxCover
            // 
            pictureBoxCover.Location = new Point(32, 2);
            pictureBoxCover.Margin = new Padding(3, 2, 3, 2);
            pictureBoxCover.Name = "pictureBoxCover";
            pictureBoxCover.Size = new Size(192, 165);
            pictureBoxCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCover.TabIndex = 0;
            pictureBoxCover.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1104, 674);
            Controls.Add(panelRight);
            Controls.Add(buttonAdaptive);
            Controls.Add(buttonLockPreset);
            Controls.Add(comboBoxPreset);
            Controls.Add(buttonEQ);
            Controls.Add(labelMeta);
            Controls.Add(buttonLoop);
            Controls.Add(listBoxSongs);
            Controls.Add(comboBoxMode);
            Controls.Add(panelEq);
            Controls.Add(trackBarVolume);
            Controls.Add(trackBar1);
            Controls.Add(labelTime);
            Controls.Add(label1);
            Controls.Add(buttonOpen);
            Controls.Add(buttonStop);
            Controls.Add(buttonPause);
            Controls.Add(buttonPlay);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            contextMenuSongs.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonPlay;
        private Button buttonPause;
        private Button buttonStop;
        private Button buttonOpen;
        private Label label1;
        private Label labelTime;
        private System.Windows.Forms.Timer timer1;
        private TrackBar trackBar1;
        private TrackBar trackBarVolume;
        private Panel panelEq;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem bandToolStripMenuItem;
        private ToolStripMenuItem bandToolStripMenuItem1;
        private ToolStripMenuItem bandToolStripMenuItem2;
        private ComboBox comboBoxMode;
        private ListBox listBoxSongs;
        private Button buttonLoop;
        private ContextMenuStrip contextMenuSongs;
        private ToolStripMenuItem playToolStripMenuItem;
        private ToolStripMenuItem loopToolStripMenuItem;
        private Label labelMeta;
        private Button buttonEQ;
        private ComboBox comboBoxPreset;
        private Button buttonLockPreset;
        private Button buttonAdaptive;
        private Panel panelRight;
        private PictureBox pictureBoxCover;
        private Label labelTitle;
        private Label labelAlbum;
        private Label labelArtist;
        private Label labelContext;
        private Label labelBassVal;
        private ProgressBar progressBass;
        private Label label2;
        private Label labelMidVal;
        private ProgressBar progressMid;
        private Label label3;
        private Label labelAction;
        private Label labelTrebleVal;
        private ProgressBar progressTreble;
        private Label label4;
    }
}
