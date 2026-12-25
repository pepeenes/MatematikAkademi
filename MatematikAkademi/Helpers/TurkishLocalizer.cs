using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace MatematikAkademi.Helpers
{
    /// <summary>DevExpress mesaj kutusu düğmelerini Türkçe gösterir.</summary>
    public class TurkishEditorsLocalizer : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            _ => base.GetLocalizedString(id)
        };
    }

    /// <summary>Grid'lerdeki arama panelini Türkçe gösterir.</summary>
    public class TurkishGridLocalizer : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.FindControlFindButton => "Ara",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.FindNullPrompt => "Aramak için yazın...",
            _ => base.GetLocalizedString(id)
        };
    }
}
