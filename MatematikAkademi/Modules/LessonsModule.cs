using DevExpress.XtraEditors;
using DevExpress.XtraTreeList;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;

namespace MatematikAkademi.Modules
{
    /// <summary>Konu anlatımları: solda konu ağacı (TreeList), sağda konu anlatımı.</summary>
    public class LessonsModule : XtraUserControl, IRefreshable
    {
        private readonly TreeList tree = new();
        private readonly LabelControl lblTitle;
        private readonly LabelControl lblInfo;
        private readonly MemoEdit memo;
        private readonly SimpleButton btnTest;
        private int selectedTopicId;
        private bool loaded;

        public LessonsModule()
        {
            var split = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 400 };

            tree.Dock = DockStyle.Fill;
            tree.OptionsBehavior.Editable = false;
            tree.OptionsView.ShowIndicator = false;
            tree.OptionsView.ShowColumns = false;
            tree.OptionsView.ShowHorzLines = false;
            tree.OptionsView.ShowVertLines = false;
            tree.OptionsSelection.EnableAppearanceFocusedCell = false;
            tree.FocusedNodeChanged += (_, e) =>
            {
                if (e.Node != null && tree.GetDataRecordByNode(e.Node) is TopicNode n) ShowTopic(n.Id);
            };
            split.Panel1.Controls.Add(tree);

            memo = Ui.ReadOnlyMemo();

            btnTest = Ui.Button("Bu Konunun Testini Çöz", (_, _) => StartTest(), 220);
            btnTest.Enabled = false;
            var bottom = Ui.Toolbar(btnTest);
            bottom.Dock = DockStyle.Bottom;

            lblInfo = Ui.Text("");
            lblInfo.Appearance.ForeColor = Color.DimGray;
            lblTitle = Ui.Title("Bir konu seçin");

            split.Panel2.Controls.Add(memo);
            split.Panel2.Controls.Add(bottom);
            split.Panel2.Controls.Add(lblInfo);
            split.Panel2.Controls.Add(lblTitle);

            Controls.Add(split);
        }

        public void RefreshData()
        {
            if (loaded) return;
            loaded = true;

            using var db = new AppDbContext();
            var nodes = db.Topics
                .OrderBy(t => t.SortOrder)
                .Select(t => new TopicNode { Id = t.Id, ParentId = t.ParentId ?? 0, Name = t.Name })
                .ToList();

            tree.KeyFieldName = nameof(TopicNode.Id);
            tree.ParentFieldName = nameof(TopicNode.ParentId);
            tree.RootValue = 0;
            tree.DataSource = nodes;
            tree.PopulateColumns();
            foreach (DevExpress.XtraTreeList.Columns.TreeListColumn col in tree.Columns)
                col.Visible = col.FieldName == nameof(TopicNode.Name);
            tree.ExpandAll();
        }

        private void ShowTopic(int topicId)
        {
            using var db = new AppDbContext();
            var t = db.Topics.Find(topicId);
            if (t == null) return;

            selectedTopicId = topicId;
            int questionCount = db.Questions.Count(q => q.TopicId == topicId);
            bool isLeaf = t.ParentId != null;

            lblTitle.Text = t.Name;
            lblInfo.Text = isLeaf
                ? $"Seviye: {t.Level}   •   {t.Summary}   •   Test: {questionCount} soru"
                : "Kategori";
            memo.Text = t.Content;
            btnTest.Enabled = isLeaf && questionCount > 0;
        }

        private void StartTest()
        {
            if (selectedTopicId == 0) return;
            using var f = new QuizForm(selectedTopicId);
            f.ShowDialog(FindForm());
        }
    }
}
