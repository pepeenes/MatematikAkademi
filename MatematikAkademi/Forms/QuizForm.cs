using System.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;

namespace MatematikAkademi.Forms
{
    /// <summary>Bir konunun testini soru soru çözdürür, sonunda sonucu kaydeder ve açıklamaları gösterir.</summary>
    public class QuizForm : XtraForm
    {
        private readonly int topicId;
        private readonly List<Question> questions;
        private readonly string[] answers;
        private int index;
        private bool finished;

        private readonly LabelControl lblProgress;
        private readonly ProgressBarControl progress = new();
        private readonly LabelControl lblQuestion;
        private readonly RadioGroup radio = new();
        private readonly SimpleButton btnPrev;
        private readonly SimpleButton btnNext;
        private readonly MemoEdit memoResult;
        private readonly PanelControl questionPanel = new();

        public QuizForm(int topicId)
        {
            this.topicId = topicId;

            string topicName;
            using (var db = new AppDbContext())
            {
                topicName = db.Topics.Find(topicId)?.Name ?? "Test";
                // Sorular her seferinde karışık sırayla gelir
                questions = db.Questions.Where(q => q.TopicId == topicId).ToList()
                              .OrderBy(_ => Random.Shared.Next()).ToList();
            }
            answers = new string[questions.Count];

            Text = $"Test — {topicName}";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(820, 600);
            MinimumSize = new Size(650, 480);

            // ---- Soru alanı ----
            questionPanel.Dock = DockStyle.Fill;
            questionPanel.BorderStyle = BorderStyles.NoBorder;
            questionPanel.Padding = new Padding(16);

            radio.Dock = DockStyle.Fill;
            radio.Properties.Columns = 1;
            radio.Properties.Appearance.Font = new Font("Segoe UI", 12f);

            lblQuestion = Ui.Text("", font: new Font("Segoe UI Semibold", 14f));
            lblQuestion.Padding = new Padding(4, 12, 4, 16);

            questionPanel.Controls.Add(radio);
            questionPanel.Controls.Add(lblQuestion);

            // ---- Sonuç alanı (test bitince görünür) ----
            memoResult = Ui.ReadOnlyMemo();
            memoResult.Visible = false;

            // ---- Üst: ilerleme ----
            lblProgress = Ui.Text("", font: Ui.SubTitleFont);
            progress.Dock = DockStyle.Top;
            progress.Height = 14;
            progress.Properties.Minimum = 0;
            progress.Properties.Maximum = Math.Max(1, questions.Count);

            // ---- Alt: butonlar ----
            btnPrev = Ui.Button("◀  Önceki", (_, _) => GoTo(-1), 130);
            btnNext = Ui.Button("Sonraki  ▶", (_, _) => NextOrFinish(), 160);
            var bottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };
            bottom.Controls.Add(btnNext);
            bottom.Controls.Add(btnPrev);

            Controls.Add(questionPanel);
            Controls.Add(memoResult);
            Controls.Add(bottom);
            Controls.Add(progress);
            Controls.Add(lblProgress);

            if (questions.Count == 0)
            {
                lblQuestion.Text = "Bu konu için henüz soru eklenmemiş.";
                btnNext.Enabled = btnPrev.Enabled = false;
                return;
            }
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            var q = questions[index];
            lblProgress.Text = $"Soru {index + 1} / {questions.Count}";
            progress.Position = index + 1;
            lblQuestion.Text = q.Text;

            radio.Properties.Items.Clear();
            radio.Properties.Items.Add(new RadioGroupItem("A", "A)  " + q.OptionA));
            radio.Properties.Items.Add(new RadioGroupItem("B", "B)  " + q.OptionB));
            radio.Properties.Items.Add(new RadioGroupItem("C", "C)  " + q.OptionC));
            radio.Properties.Items.Add(new RadioGroupItem("D", "D)  " + q.OptionD));
            radio.EditValue = answers[index];

            btnPrev.Enabled = index > 0;
            btnNext.Text = index == questions.Count - 1 ? "Testi Bitir  ✓" : "Sonraki  ▶";
        }

        private void SaveCurrentAnswer() => answers[index] = radio.EditValue as string;

        private void GoTo(int delta)
        {
            SaveCurrentAnswer();
            index = Math.Clamp(index + delta, 0, questions.Count - 1);
            ShowQuestion();
        }

        private void NextOrFinish()
        {
            if (finished)
            {
                Close();
                return;
            }

            SaveCurrentAnswer();
            if (answers[index] == null)
            {
                Ui.Warn("Lütfen bir seçenek işaretleyin.");
                return;
            }

            if (index < questions.Count - 1)
            {
                GoTo(+1);
                return;
            }

            if (Ui.Confirm("Testi bitirmek istiyor musunuz?")) Finish();
        }

        private void Finish()
        {
            finished = true;
            int correct = questions.Where((q, i) => answers[i] == q.CorrectOption).Count();
            int percent = correct * 100 / questions.Count;

            using (var db = new AppDbContext())
            {
                db.TestResults.Add(new TestResult
                {
                    UserId = Session.UserId, TopicId = topicId,
                    CorrectCount = correct, TotalCount = questions.Count
                });
                db.SaveChanges();
            }

            var sb = new StringBuilder();
            sb.AppendLine($"SONUÇ: {questions.Count} sorudan {correct} doğru  (%{percent})");
            sb.AppendLine(percent switch
            {
                100 => "Mükemmel! Tüm soruları doğru cevapladınız.",
                >= 70 => "Çok iyi! Konuyu büyük ölçüde kavramışsınız.",
                >= 40 => "Fena değil. Konu anlatımını bir kez daha gözden geçirmenizi öneririz.",
                _ => "Konu anlatımını tekrar okuyup testi yeniden çözmeyi deneyin."
            });
            sb.AppendLine();
            sb.AppendLine(new string('─', 60));

            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                bool ok = answers[i] == q.CorrectOption;
                sb.AppendLine();
                sb.AppendLine($"{i + 1}. {q.Text}");
                sb.AppendLine($"   Sizin cevabınız: {answers[i] ?? "-"}   {(ok ? "✓ Doğru" : "✗ Yanlış")}");
                if (!ok) sb.AppendLine($"   Doğru cevap: {q.CorrectOption}) {OptionText(q, q.CorrectOption)}");
                sb.AppendLine($"   Açıklama: {q.Explanation}");
            }

            memoResult.Text = sb.ToString();
            questionPanel.Visible = false;
            memoResult.Visible = true;
            memoResult.BringToFront();

            lblProgress.Text = $"Test tamamlandı — %{percent}";
            btnPrev.Visible = false;
            btnNext.Text = "Kapat";
        }

        private static string OptionText(Question q, string option) => option switch
        {
            "A" => q.OptionA,
            "B" => q.OptionB,
            "C" => q.OptionC,
            "D" => q.OptionD,
            _ => ""
        };
    }
}
