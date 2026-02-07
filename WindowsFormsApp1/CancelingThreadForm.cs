using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class CancelingThreadForm : Form
    {
        //delay
        private const int MinVisibleMilliseconds = 1500;

        private CancellationTokenSource _cts;

        public Func<CancellationToken, IProgress<int>, object> Work { get; set; }

        
        public object Result { get; private set; }

        public Exception Error { get; private set; }

        public long ElapsedMilliseconds { get; private set; }

        public CancelingThreadForm()
        {
            InitializeComponent();
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            labelPercent.Text = "0%";

            Shown += OnShownStartWork;
        }

        private async void OnShownStartWork(object sender, EventArgs e)
        {
            if (Work == null)
            {
                Error = new InvalidOperationException("No Work delegate was provided.");
                DialogResult = DialogResult.Abort;
                Close();
                return;
            }

            _cts = new CancellationTokenSource();

            var progress = new Progress<int>(p =>
            {
                if (p < 0) p = 0;
                if (p > 100) p = 100;
                progressBar1.Value = p;
                labelPercent.Text = p + "%";
            });

            try
            {
                var sw = Stopwatch.StartNew();
                Result = await Task.Run(() => Work(_cts.Token, progress), _cts.Token);
                sw.Stop();
                ElapsedMilliseconds = sw.ElapsedMilliseconds;

                await EnsureMinVisibleAndAnimateTo100(sw.ElapsedMilliseconds);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (OperationCanceledException)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                Error = ex;
                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            buttonCancel.Enabled = false;
            _cts?.Cancel();
        }

        private async Task EnsureMinVisibleAndAnimateTo100(long workElapsedMs)
        {
            
            if (workElapsedMs >= MinVisibleMilliseconds)
            {
                SetProgressSafe(100);
                return;
            }

            int remaining = (int)(MinVisibleMilliseconds - workElapsedMs);
            if (remaining < 0) remaining = 0;

            int start = progressBar1.Value;
            if (start < 0) start = 0;
            if (start > 100) start = 100;

            
            const int tickMs = 50;
            int steps = Math.Max(1, remaining / tickMs);
            for (int i = 1; i <= steps; i++)
            {
                int p = start + (int)Math.Round((100 - start) * (i / (double)steps));
                SetProgressSafe(p);
              
                await Task.Delay(tickMs, _cts.Token);
            }

           
            int leftover = remaining - steps * tickMs;
            if (leftover > 0)
                await Task.Delay(leftover, _cts.Token);

            SetProgressSafe(100);
        }

        private void SetProgressSafe(int p)
        {
            if (p < 0) p = 0;
            if (p > 100) p = 100;
            progressBar1.Value = p;
            labelPercent.Text = p + "%";
        }
    }
}
