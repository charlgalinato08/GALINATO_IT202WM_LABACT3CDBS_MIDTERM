using System;
using System.Drawing;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtBudget;
        private TextBox txtCost;
        private TextBox txtImportance;
        private ComboBox cmbUrgency;
        private ComboBox cmbRisk;
        private Button btnEvaluate;
        private Button btnReset;
        private Label lblAffordability;
        private Label lblPriority;
        private Label lblRisk;
        private Label lblDecision;
        private Label lblExplanation;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Life Decision Support System";
            this.Size = new Size(520, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9.5f);

            int labelX = 20;
            int inputX = 200;
            int rowHeight = 45;
            int startY = 20;

            Label lblTitle = new Label();
            lblTitle.Text = "Life Decision Support System";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 80, 160);
            lblTitle.Location = new Point(labelX, startY);
            lblTitle.Size = new Size(460, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            startY += 50;

            AddLabel("Budget (PHP):", labelX, startY);
            txtBudget = new TextBox();
            txtBudget.Location = new Point(inputX, startY);
            txtBudget.Size = new Size(270, 25);
            this.Controls.Add(txtBudget);
            startY += rowHeight;

            AddLabel("Estimated Cost (PHP):", labelX, startY);
            txtCost = new TextBox();
            txtCost.Location = new Point(inputX, startY);
            txtCost.Size = new Size(270, 25);
            this.Controls.Add(txtCost);
            startY += rowHeight;

            AddLabel("Urgency Level:", labelX, startY);
            cmbUrgency = new ComboBox();
            cmbUrgency.Location = new Point(inputX, startY);
            cmbUrgency.Size = new Size(270, 25);
            cmbUrgency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrgency.Items.AddRange(new string[] { "Low", "Medium", "High" });
            this.Controls.Add(cmbUrgency);
            startY += rowHeight;

            AddLabel("Importance Level (1-10):", labelX, startY);
            txtImportance = new TextBox();
            txtImportance.Location = new Point(inputX, startY);
            txtImportance.Size = new Size(270, 25);
            this.Controls.Add(txtImportance);
            startY += rowHeight;

            AddLabel("Risk Level:", labelX, startY);
            cmbRisk = new ComboBox();
            cmbRisk.Location = new Point(inputX, startY);
            cmbRisk.Size = new Size(270, 25);
            cmbRisk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRisk.Items.AddRange(new string[] { "Low", "Medium", "High" });
            this.Controls.Add(cmbRisk);
            startY += rowHeight + 10;

            btnEvaluate = new Button();
            btnEvaluate.Text = "Evaluate";
            btnEvaluate.Location = new Point(labelX, startY);
            btnEvaluate.Size = new Size(120, 35);
            btnEvaluate.BackColor = Color.FromArgb(30, 80, 160);
            btnEvaluate.ForeColor = Color.White;
            btnEvaluate.FlatStyle = FlatStyle.Flat;
            btnEvaluate.Click += new EventHandler(btnEvaluate_Click);
            this.Controls.Add(btnEvaluate);

            btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Location = new Point(160, startY);
            btnReset.Size = new Size(120, 35);
            btnReset.BackColor = Color.FromArgb(180, 50, 50);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Click += new EventHandler(btnReset_Click);
            this.Controls.Add(btnReset);
            startY += 55;

            Panel pnlResults = new Panel();
            pnlResults.Location = new Point(labelX, startY);
            pnlResults.Size = new Size(460, 210);
            pnlResults.BorderStyle = BorderStyle.FixedSingle;
            pnlResults.BackColor = Color.White;
            this.Controls.Add(pnlResults);

            Label lblResultTitle = new Label();
            lblResultTitle.Text = "Results";
            lblResultTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(30, 80, 160);
            lblResultTitle.Location = new Point(10, 8);
            lblResultTitle.Size = new Size(430, 22);
            pnlResults.Controls.Add(lblResultTitle);

            int ry = 35;
            lblAffordability = AddResultLabel(pnlResults, "Affordability: ", ry); ry += 30;
            lblPriority = AddResultLabel(pnlResults, "Priority Score: ", ry); ry += 30;
            lblRisk = AddResultLabel(pnlResults, "Risk Level: ", ry); ry += 30;
            lblDecision = AddResultLabel(pnlResults, "Final Decision: ", ry); ry += 30;
            lblExplanation = AddResultLabel(pnlResults, "Explanation: ", ry);
            lblExplanation.Size = new Size(430, 40);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y + 3);
            lbl.Size = new Size(175, 22);
            this.Controls.Add(lbl);
        }

        private Label AddResultLabel(Panel panel, string text, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(10, y);
            lbl.Size = new Size(430, 22);
            lbl.Font = new Font("Segoe UI", 9.5f);
            panel.Controls.Add(lbl);
            return lbl;
        }
    }
}
