using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;

namespace QR_Generator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            GenerateQR();
        }

        private void GenerateQR()
        {
            string text = txtURL.Text.Trim();
            if (text != "")
            {
                QRCodeGenerator codeGenerator = new QRCodeGenerator();
                try
                {                  
                    QRCodeData codeData = codeGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.H);
                    QRCode qrCode = new QRCode(codeData);

                    pictureBoxQR.Image = qrCode.GetGraphic(100);
                    if (MessageBox.Show("Save QR Code?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        SaveFileDialog sfd = new SaveFileDialog();
                        sfd.Title = "Save QR Code";
                        sfd.Filter = "png|*.png";
                        sfd.FileName = "My QR Code";
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            pictureBoxQR.Image.Save(sfd.FileName);
                            MessageBox.Show("QR Code Saved!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtURL.Text = "";
                            pictureBoxQR.Image = null;
                            pictureBoxQR.Refresh();                            
                        }                        
                    }                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }       
                finally { codeGenerator?.Dispose(); }
            }
        }
    }
}
