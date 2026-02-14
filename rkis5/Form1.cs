using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using rkis5.UserClasses;

namespace rkis5
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxEmail.Text = "serzkus838@gmail.com";
            textBoxName.Text = "Кущян Сергей Саргисович";

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            comboBox1.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private bool IsNullOrWhiteSpaceTextBox()
        {
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxSubject.Text) ||
                string.IsNullOrWhiteSpace(textBoxBody.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return true;
            }

            return false;
        }
        private void TextBoxIsCleaning()
        {
            DialogResult result = MessageBox.Show(
                "Очистить поля ввода?",
                "Сообщение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                foreach (TextBox textBox in Controls.OfType<TextBox>())
                {
                    textBox.Text = string.Empty;
                }
            }
        }
        private InfoEmail SetInfoEmail(EmailsTypes type)
        {
            StringPair toInfo =
                new StringPair(textBoxEmail.Text, textBoxName.Text);

            string subject = textBoxSubject.Text;

            string body =
                $"{DateTime.Now}\n" +
                $"{Dns.GetHostName()}\n" +
                $"{Dns.GetHostAddresses(Dns.GetHostName()).First()}\n" +
                $"{textBoxBody.Text}";

            if (type == EmailsTypes.Gmail)
            {
                return new InfoGMail(toInfo, subject, body);
            }

            return new InfoMailRu(toInfo, subject, body);
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (IsNullOrWhiteSpaceTextBox())
                return;

            try
            {
                EmailsTypes type =
                    comboBox1.SelectedItem.ToString() == "GMail"
                        ? EmailsTypes.Gmail
                        : EmailsTypes.MailRu;

                SendingEmail sendingEmail =
                    new SendingEmail(SetInfoEmail(type));

                sendingEmail.Send();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Письмо отправлено!");

            TextBoxIsCleaning();
        }


    }
}
