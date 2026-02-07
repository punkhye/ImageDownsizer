using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    

    public partial class AfterUploadForm : Form
    {
        private Bitmap _ownedBitmap;
        
        public AfterUploadForm()
        {
            InitializeComponent();
          
        }

        public void ShowResult(Bitmap original, Bitmap resized, double resizeNum, long elapsedMs)
        {
            if (original == null) throw new ArgumentNullException(nameof(original));
            if (resized == null) throw new ArgumentNullException(nameof(resized));

            labelOrgSize.Text = $"Width: {original.Width} ; Height {original.Height}";
            labelAfterResize.Text = $"Width: {resized.Width} ; Height {resized.Height}";
            labelPerf.Text = $"{resizeNum}% | Time: {elapsedMs} ms";

            
            _ownedBitmap?.Dispose();
            _ownedBitmap = (Bitmap)resized.Clone();

            image1.Image?.Dispose();
            image1.Image = _ownedBitmap;

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _ownedBitmap?.Dispose();
        }

     

        


    }
}
