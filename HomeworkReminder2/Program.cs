using System;
using System.Drawing;
using System.Windows.Forms;

namespace HomeworkFormApp
{
    public class HomeworkForm : Form
    {
        private Label lblHomeworkID;
        private TextBox txtHomeworkID;
        private Label lblHomeworkTitle;
        private TextBox txtHomeworkTitle;
        private Label lblSubject;
        private ComboBox cmbSubject;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnAdd;

        public HomeworkForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // HomeworkID Label + TextBox
            lblHomeworkID = new Label { Text = "รหัสการบ้าน:", Location = new Point(20, 20), Size = new Size(100, 23) };
            txtHomeworkID = new TextBox { Location = new Point(130, 22), Size = new Size(200, 20) };

            // HomeworkTitle Label + TextBox
            lblHomeworkTitle = new Label { Text = "ชื่อเรื่อง:", Location = new Point(20, 60), Size = new Size(100, 23) };
            txtHomeworkTitle = new TextBox { Location = new Point(130, 62), Size = new Size(200, 20) };

            // Subject Label + ComboBox
            lblSubject = new Label { Text = "รายวิชา:", Location = new Point(20, 100), Size = new Size(100, 23) };
            cmbSubject = new ComboBox { Location = new Point(130, 102), Size = new Size(200, 21), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSubject.Items.AddRange(new object[] { "คณิต", "วิทย์", "อังกฤษ" });

            // Status Label + ComboBox
            lblStatus = new Label { Text = "สถานะ:", Location = new Point(20, 140), Size = new Size(100, 23) };
            cmbStatus = new ComboBox { Location = new Point(130, 142), Size = new Size(200, 21), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Not Started", "Doing", "Finished" });

            // Add Button
            btnAdd = new Button { Text = "Add", Location = new Point(130, 180), Size = new Size(100, 35) };
            btnAdd.Click += BtnAdd_Click;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                lblHomeworkID, txtHomeworkID,
                lblHomeworkTitle, txtHomeworkTitle,
                lblSubject, cmbSubject,
                lblStatus, cmbStatus,
                btnAdd
            });

            // Form properties
            this.Text = "Homework Form";
            this.Size = new Size(370, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Validation HomeworkID
            if (string.IsNullOrWhiteSpace(txtHomeworkID.Text))
            {
                MessageBox.Show("กรุณากรอกรหัสการบ้าน", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHomeworkID.Focus();
                return;
            }

            // Validation HomeworkTitle
            if (string.IsNullOrWhiteSpace(txtHomeworkTitle.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อเรื่องการบ้าน", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHomeworkTitle.Focus();
                return;
            }

            // Success MessageBox
            string subject = cmbSubject.SelectedItem?.ToString() ?? "ไม่เลือก";
            string status = cmbStatus.SelectedItem?.ToString() ?? "ไม่เลือก";

            string summary = $"เพิ่มการบ้านสำเร็จ!\n\n" +
                           $"รหัส: {txtHomeworkID.Text}\n" +
                           $"ชื่อ: {txtHomeworkTitle.Text}\n" +
                           $"วิชา: {subject}\n" +
                           $"สถานะ: {status}";

            MessageBox.Show(summary, "สรุปข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new HomeworkForm());
        }
    }
}