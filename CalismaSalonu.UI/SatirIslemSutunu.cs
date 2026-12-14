using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

/// <summary>
/// Bir satır üzerinde yapılabilecek işlem (düzenle, sil, paket sat ...).
/// Gorunur verilirse işlem sadece o koşulu sağlayan satırlarda gösterilir.
/// </summary>
public record SatirIslemi(string Ipucu, SvgImage Ikon, Action<object> Calistir, Func<object, bool>? Gorunur = null);

/// <summary>
/// Listelerin en solunda, her satırda küçük ikon butonları gösteren sütun.
/// Fareyle ikonun üzerine gelince ne yaptığı ipucu olarak görünür.
/// </summary>
public class SatirIslemSutunu
{
    private const string Alan = "__Islemler";
    private const int ButonGenisligi = 28;

    private readonly GridView _view;
    private readonly SatirIslemi[] _islemler;
    private readonly Dictionary<int, RepositoryItemButtonEdit> _editorler = new();   // görünür işlem kombinasyonu → editör
    private readonly RepositoryItemTextEdit _bosEditor = new() { ReadOnly = true };

    public SatirIslemSutunu(GridView view, params SatirIslemi[] islemler)
    {
        _view = view;
        _islemler = islemler;
        _view.GridControl.RepositoryItems.Add(_bosEditor);

        // Sadece işlem sütunu "düzenlenebilir" (butonlar tıklanabilsin diye); diğer sütunlar salt okunur kalır
        _view.OptionsBehavior.Editable = true;
        _view.OptionsBehavior.EditorShowMode = EditorShowMode.MouseDown;
        _view.ShowingEditor += (s, e) =>
            e.Cancel = _view.FocusedColumn?.FieldName != Alan || _view.GetFocusedRow() is null;
        _view.CustomRowCellEdit += View_CustomRowCellEdit;
    }

    /// <summary>Veri bağlandıktan sonra çağrılır; sütun yoksa en sola ekler.</summary>
    public void Uygula()
    {
        if (_view.Columns[Alan] is not null) return;

        var sutun = _view.Columns.AddVisible(Alan, string.Empty);
        sutun.UnboundDataType = typeof(string);
        sutun.ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        sutun.OptionsColumn.ShowCaption = false;
        sutun.OptionsColumn.AllowSort = DefaultBoolean.False;
        sutun.OptionsColumn.AllowMove = false;
        sutun.OptionsColumn.AllowSize = false;
        sutun.OptionsColumn.FixedWidth = true;
        sutun.OptionsFilter.AllowFilter = false;
        sutun.OptionsColumn.Printable = DefaultBoolean.False;   // Excel ve yazdırmada görünmesin
        sutun.Fixed = FixedStyle.Left;

        int genislik = _islemler.Length * ButonGenisligi + 8;
        sutun.MinWidth = genislik;
        sutun.MaxWidth = genislik;
        sutun.Width = genislik;
        sutun.VisibleIndex = 0;
    }

    private void View_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
    {
        if (e.Column.FieldName != Alan) return;
        var satir = _view.GetRow(e.RowHandle);
        if (satir is null) return;

        // Bu satırda görünecek işlemler (bit maskesi)
        int maske = 0;
        for (int i = 0; i < _islemler.Length; i++)
            if (_islemler[i].Gorunur?.Invoke(satir) ?? true)
                maske |= 1 << i;

        e.RepositoryItem = maske == 0 ? _bosEditor : Editor(maske);
    }

    private RepositoryItemButtonEdit Editor(int maske)
    {
        if (_editorler.TryGetValue(maske, out var editor)) return editor;

        editor = new RepositoryItemButtonEdit { TextEditStyle = TextEditStyles.HideTextEditor };
        editor.Buttons.Clear();
        for (int i = 0; i < _islemler.Length; i++)
        {
            if ((maske & (1 << i)) == 0) continue;
            var islem = _islemler[i];
            var buton = new EditorButton(ButtonPredefines.Glyph)
            {
                ToolTip = islem.Ipucu,
                Tag = islem,
                Width = ButonGenisligi - 4
            };
            buton.ImageOptions.SvgImage = islem.Ikon;
            buton.ImageOptions.SvgImageSize = new Size(16, 16);
            editor.Buttons.Add(buton);
        }

        editor.ButtonClick += (s, e) =>
        {
            if (e.Button.Tag is not SatirIslemi islem || _view.GetFocusedRow() is not { } satir) return;
            _view.CloseEditor();
            // Editör kapandıktan sonra çalıştır (pencere açma, listeyi yenileme vb. güvenli olsun)
            _view.GridControl.BeginInvoke(new Action(() => islem.Calistir(satir)));
        };

        _view.GridControl.RepositoryItems.Add(editor);
        _editorler[maske] = editor;
        return editor;
    }
}
