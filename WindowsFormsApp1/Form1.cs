using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double downscalingNum;
        public Form1()
        {
            InitializeComponent();
            
           
        }

        private void buttonUpload_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textDownScalingNum.Text))
            {
                if (!double.TryParse(textDownScalingNum.Text, out var num))
                {
                    MessageBox.Show("Put a valid number ");
                    return;
                }

                this.downscalingNum = num;

                try
                {
                    using (OpenFileDialog dialog = new OpenFileDialog())
                    {
                        dialog.Filter = "JPG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG Files (*.png)|*.png|BMP Files (*.bmp)|*.bmp|All Files (*.*)|*.*";
                        if (dialog.ShowDialog() != DialogResult.OK)
                            return;

                        string imageLocation = dialog.FileName;

                        
                        using (var original = (Bitmap)Bitmap.FromFile(imageLocation))
                        {
                            //  sequential alg
                            var mode = ImageDownscaler.Mode.Sequential;

                            using (var progressForm = new CancelingThreadForm())
                            {
                                progressForm.Text = "Resizing...";

                                progressForm.Work = (token, progress) =>
                                {
                                    
                                    return ImageDownscaler.DownscaleWeightedAverage(original, downscalingNum, mode, progress, token);
                                };

                                var result = progressForm.ShowDialog(this);

                                if (result == DialogResult.OK)
                                {
                                    var resized = (Bitmap)progressForm.Result;
                                    var afterUploadForm = new AfterUploadForm();
                                    afterUploadForm.ShowResult(original, resized, downscalingNum, progressForm.ElapsedMilliseconds);
                                    afterUploadForm.Show();
                                    resized.Dispose();
                                }
                                else if (result == DialogResult.Cancel)
                                {
                                    // if its  canceled do not show anything
                                    
                                }
                                else
                                {
                                    MessageBox.Show(progressForm.Error?.Message ?? " error");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            else { MessageBox.Show("Put a number please"); }
        }
    }
}
