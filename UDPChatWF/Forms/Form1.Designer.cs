namespace UDPChatWF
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
            txtMessage = new TextBox();
            btnSend = new Button();
            lbl = new Label();
            chatHistory = new ListBox();
            rtxtChat = new RichTextBox();
            SuspendLayout();
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(92, 305);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(445, 32);
            txtMessage.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(543, 305);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(104, 31);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(605, 24);
            lbl.Name = "lbl";
            lbl.Size = new Size(90, 20);
            lbl.TabIndex = 3;
            lbl.Text = "Chat History";
            // 
            // chatHistory
            // 
            chatHistory.FormattingEnabled = true;
            chatHistory.Location = new Point(575, 57);
            chatHistory.Name = "chatHistory";
            chatHistory.Size = new Size(150, 224);
            chatHistory.TabIndex = 4;
            // 
            // rtxtChat
            // 
            rtxtChat.Location = new Point(92, 36);
            rtxtChat.Name = "rtxtChat";
            rtxtChat.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtxtChat.Size = new Size(445, 263);
            rtxtChat.TabIndex = 5;
            rtxtChat.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 409);
            Controls.Add(rtxtChat);
            Controls.Add(chatHistory);
            Controls.Add(lbl);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMessage;
        private Button btnSend;
        private Label lbl;
        private ListBox chatHistory;
        private RichTextBox rtxtChat;
    }
}
