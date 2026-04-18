using System;
using System.Drawing;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        private string CheckAffordability(double budget, double cost)
        {
            double ratio = cost / budget;
            if (ratio <= 0.75)
                return "Affordable";
            else if (ratio <= 1.0)
                return "Critical";
            else
                return "Not Affordable";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;
            if (urgency == "Low") urgencyWeight = 1;
            else if (urgency == "Medium") urgencyWeight = 2;
            else if (urgency == "High") urgencyWeight = 3;

            return importance * urgencyWeight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            else if (riskLevel == "Medium") return "Moderate";
            else return "High Risk";
        }

        private string GenerateDecision(string affordability, int priorityScore, string risk)
        {
            if (affordability == "Affordable" && priorityScore >= 20 && risk == "Safe")
                return "Proceed Immediately";
            else if (affordability == "Affordable" && risk != "High Risk")
                return "Proceed with Caution";
            else if (affordability == "Critical" || priorityScore < 10)
                return "Delay Decision";
            else
                return "Not Recommended";
        }

        private string GenerateExplanation(string affordability, int priorityScore, string risk, string decision)
        {
            string explanation = "";

            if (affordability == "Not Affordable")
                explanation += "Your budget does not cover the estimated cost. ";
            else if (affordability == "Critical")
                explanation += "Your budget barely covers the cost — consider saving more. ";
            else
                explanation += "Financially, this decision looks feasible. ";

            if (priorityScore >= 20)
                explanation += "This is a high-priority matter. ";
            else if (priorityScore >= 10)
                explanation += "This has moderate priority. ";
            else
                explanation += "This does not seem urgent or important enough right now. ";

            if (risk == "High Risk")
                explanation += "The risk level is high — proceed carefully or reconsider.";
            else if (risk == "Moderate")
                explanation += "There is moderate risk involved.";
            else
                explanation += "The risk is manageable.";

            return explanation;
        }

        private void DisplayResult(string affordability, int priorityScore, string risk, string decision, string explanation)
        {
            lblAffordability.Text = "Affordability: " + affordability;
            lblPriority.Text = "Priority Score: " + priorityScore.ToString();
            lblRisk.Text = "Risk Level: " + risk;
            lblDecision.Text = "Final Decision: " + decision;
            lblExplanation.Text = "Explanation: " + explanation;
        }

        private void ResetForm()
        {
            txtBudget.Clear();
            txtCost.Clear();
            cmbUrgency.SelectedIndex = -1;
            txtImportance.Clear();
            cmbRisk.SelectedIndex = -1;
            lblAffordability.Text = "Affordability: ";
            lblPriority.Text = "Priority Score: ";
            lblRisk.Text = "Risk Level: ";
            lblDecision.Text = "Final Decision: ";
            lblExplanation.Text = "Explanation: ";
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text)
                || cmbUrgency.SelectedIndex == -1 || cmbRisk.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Budget, Cost, and Importance must be numeric.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            int importance = (int)double.Parse(txtImportance.Text);
            string urgency = cmbUrgency.SelectedItem.ToString();
            string riskInput = cmbRisk.SelectedItem.ToString();

            if (importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance Level must be between 1 and 10.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string risk = EvaluateRisk(riskInput);
            string decision = GenerateDecision(affordability, priorityScore, risk);
            string explanation = GenerateExplanation(affordability, priorityScore, risk, decision);

            DisplayResult(affordability, priorityScore, risk, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
