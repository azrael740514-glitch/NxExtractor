namespace NxExtractor;

/// <summary>Textos de la interfaz y del log. Orden de columnas: en, es, fr, ja, de, zh-CN.</summary>
public static class L
{
    public static readonly (string Code, string Name)[] Languages =
    {
        ("en", "English"), ("es", "Español"), ("fr", "Français"), ("ja", "日本語"), ("de", "Deutsch"), ("zh-CN", "简体中文")
    };

    private static int _index;

    public static string Current
    {
        get => Languages[_index].Code;
        set
        {
            int i = Array.FindIndex(Languages, l => l.Code == value);
            _index = i < 0 ? 0 : i;
        }
    }

    public static string CurrentName => Languages[_index].Name;

    public static string T(string key) =>
        Strings.TryGetValue(key, out var s) ? s[_index] : key;

    public static string F(string key, params object[] args) => string.Format(T(key), args);

    private static readonly Dictionary<string, string[]> Strings = new()
    {
        // ---------- Interfaz ----------
        ["language"] = new[] { "Language", "Idioma", "Langue", "言語", "Sprache", "语言" },
        ["chooseLanguage"] = new[] { "Choose the interface language:", "Elige el idioma de la interfaz:", "Choisissez la langue de l’interface :", "表示言語を選択してください:", "Sprache der Oberfläche wählen:", "请选择界面语言：" },
        ["ok"] = new[] { "OK", "Aceptar", "OK", "OK", "OK", "确定" },
        ["cancel"] = new[] { "Cancel", "Cancelar", "Annuler", "キャンセル", "Abbrechen", "取消" },
        ["keys"] = new[] { "Keys", "Claves", "Clés", "キー", "Schlüssel", "密钥文件" },
        ["titleKeysOpt"] = new[] { "title.keys (optional)", "title.keys (opcional)", "title.keys (facultatif)", "title.keys (任意)", "title.keys (optional)", "title.keys（可选）" },
        ["filterKeys"] = new[] { "Keys (*.keys)|*.keys|All files (*.*)|*.*", "Keys (*.keys)|*.keys|Todos (*.*)|*.*", "Clés (*.keys)|*.keys|Tous les fichiers (*.*)|*.*", "キー (*.keys)|*.keys|すべてのファイル (*.*)|*.*", "Schlüssel (*.keys)|*.keys|Alle Dateien (*.*)|*.*", "密钥文件 (*.keys)|*.keys|所有文件 (*.*)|*.*" },
        ["filterRoms"] = new[]
        {
            "Switch ROMs (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|All files (*.*)|*.*",
            "Roms de Switch (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|Todos (*.*)|*.*",
            "ROM Switch (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|Tous les fichiers (*.*)|*.*",
            "Switch ROM (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|すべてのファイル (*.*)|*.*",
            "Switch-ROMs (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|Alle Dateien (*.*)|*.*",
            "Switch 镜像文件 (*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx)|*.nsp;*.nsz;*.xci;*.xcz;*.nup;*.nx|所有文件 (*.*)|*.*"
        },
        ["tabExtract"] = new[] { "Extract", "Extraer", "Extraire", "展開", "Extrahieren", "解包提取" },
        ["tabConvert"] = new[] { "Convert", "Convertir", "Convertir", "変換", "Konvertieren", "格式转换" },
        ["game"] = new[] { "Game", "Juego", "Jeu", "ゲーム", "Spiel", "游戏文件" },
        ["baseGame"] = new[] { "Base game", "Juego base", "Jeu de base", "ベースゲーム", "Basisspiel", "游戏本体" },
        ["update"] = new[] { "Update", "Update", "Mise à jour", "アップデート", "Update", "更新补丁" },
        ["dlc"] = new[] { "DLC", "DLC", "DLC", "DLC", "DLC", "DLC" },
        ["add"] = new[] { "Add...", "Añadir...", "Ajouter...", "追加...", "Hinzufügen...", "添加..." },
        ["remove"] = new[] { "Remove", "Quitar", "Retirer", "削除", "Entfernen", "移除" },
        ["clearList"] = new[] { "Clear", "Vaciar", "Vider", "クリア", "Leeren", "清空" },
        ["output"] = new[] { "Output", "Salida", "Sortie", "出力", "Ausgabe", "输出设置" },
        ["folder"] = new[] { "Folder", "Carpeta", "Dossier", "フォルダー", "Ordner", "输出目录" },
        ["nacpIcons"] = new[] { "control.nacp + icons", "control.nacp + iconos", "control.nacp + icônes", "control.nacp + アイコン", "control.nacp + Symbole", "control.nacp + 图标" },
        ["extractBtn"] = new[] { "Extract", "Extraer", "Extraire", "展開", "Extrahieren", "开始解包" },
        ["filesGroup"] = new[] { "Files (NSP / NSZ / XCI / XCZ) — drag here", "Archivos (NSP / NSZ / XCI / XCZ) — arrastra aquí", "Fichiers (NSP / NSZ / XCI / XCZ) — glissez-les ici", "ファイル (NSP / NSZ / XCI / XCZ) — ここにドラッグ", "Dateien (NSP / NSZ / XCI / XCZ) — hierher ziehen", "文件列表 (NSP / NSZ / XCI / XCZ) — 可直接拖放至此" },
        ["toNsp"] = new[] { "to NSP (XCI → NSP, NSZ → NSP)", "a NSP (XCI → NSP, NSZ → NSP)", "en NSP (XCI → NSP, NSZ → NSP)", "NSP へ (XCI → NSP, NSZ → NSP)", "nach NSP (XCI → NSP, NSZ → NSP)", "转为 NSP (XCI → NSP, NSZ → NSP)" },
        ["toNsz"] = new[] { "to NSZ (NSP → NSZ, XCI → NSZ)", "a NSZ (NSP → NSZ, XCI → NSZ)", "en NSZ (NSP → NSZ, XCI → NSZ)", "NSZ へ (NSP → NSZ, XCI → NSZ)", "nach NSZ (NSP → NSZ, XCI → NSZ)", "转为 NSZ (NSP → NSZ, XCI → NSZ)" },
        ["zstdLevel"] = new[] { "zstd level:", "Nivel zstd:", "Niveau zstd :", "zstd レベル:", "zstd-Stufe:", "zstd 压缩级别：" },
        ["conversion"] = new[] { "Conversion", "Conversión", "Conversion", "変換設定", "Konvertierung", "转换模式" },
        ["outputFolder"] = new[] { "Output folder", "Carpeta de salida", "Dossier de sortie", "出力フォルダー", "Ausgabeordner", "输出文件夹" },
        ["convertBtn"] = new[] { "Convert", "Convertir", "Convertir", "変換", "Konvertieren", "开始转换" },

        // ---------- Mensajes ----------
        ["errProd"] = new[] { "Select a valid prod.keys file.", "Selecciona un prod.keys válido.", "Sélectionnez un fichier prod.keys valide.", "有効な prod.keys を選択してください。", "Wähle eine gültige prod.keys-Datei.", "请选择有效的 prod.keys 文件。" },
        ["errTitle"] = new[] { "The title.keys file does not exist.", "El title.keys no existe.", "Le fichier title.keys n’existe pas.", "title.keys が見つかりません。", "Die title.keys-Datei existiert nicht.", "指定的 title.keys 文件不存在。" },
        ["errNoInput"] = new[] { "Add at least a game, update or DLC.", "Añade al menos un juego, update o DLC.", "Ajoutez au moins un jeu, une mise à jour ou un DLC.", "ゲーム、アップデート、DLC のいずれかを追加してください。", "Füge mindestens ein Spiel, Update oder DLC hinzu.", "请至少添加一个游戏本体、更新补丁或 DLC。" },
        ["errMissing"] = new[] { "One of the input files does not exist.", "Algún archivo de entrada no existe.", "Un des fichiers d’entrée n’existe pas.", "存在しない入力ファイルがあります。", "Eine der Eingabedateien existiert nicht.", "部分输入文件不存在。" },
        ["errOut"] = new[] { "Select an output folder.", "Selecciona una carpeta de salida.", "Sélectionnez un dossier de sortie.", "出力フォルダーを選択してください。", "Wähle einen Ausgabeordner.", "请选择输出文件夹。" },
        ["errNoFiles"] = new[] { "Add at least one file.", "Añade al menos un archivo.", "Ajoutez au moins un fichier.", "ファイルを 1 つ以上追加してください。", "Füge mindestens eine Datei hinzu.", "请至少添加一个文件。" },
        ["error"] = new[] { "Error", "Error", "Erreur", "エラー", "Fehler", "错误" },
        ["extractDone"] = new[] { "Extraction finished. Open the output folder?", "Extracción terminada. ¿Abrir la carpeta de salida?", "Extraction terminée. Ouvrir le dossier de sortie ?", "展開が完了しました。出力フォルダーを開きますか?", "Extraktion abgeschlossen. Ausgabeordner öffnen?", "解包完成。是否打开输出文件夹？" },
        ["convDoneLog"] = new[] { "Finished: {0}/{1} converted.", "Terminado: {0}/{1} convertidos.", "Terminé : {0}/{1} convertis.", "完了: {0}/{1} 件変換しました。", "Fertig: {0}/{1} konvertiert.", "完成：已转换 {0}/{1} 个文件。" },
        ["convDoneMsg"] = new[] { "{0} of {1} files converted. Open the output folder?", "{0} de {1} archivos convertidos. ¿Abrir la carpeta de salida?", "{0} fichier(s) sur {1} converti(s). Ouvrir le dossier de sortie ?", "{1} 件中 {0} 件を変換しました。出力フォルダーを開きますか?", "{0} von {1} Dateien konvertiert. Ausgabeordner öffnen?", "已转换 {0}/{1} 个文件。是否打开输出文件夹？" },

        // ---------- Log de los motores ----------
        ["logOpening"] = new[] { "Opening [{0}] {1}", "Abriendo [{0}] {1}", "Ouverture [{0}] {1}", "開いています [{0}] {1}", "Öffne [{0}] {1}", "正在打开 [{0}] {1}" },
        ["kindBase"] = new[] { "Base", "Base", "Base", "ベース", "Basis", "本体" },
        ["kindUpdate"] = new[] { "Update", "Update", "Mise à jour", "アップデート", "Update", "补丁" },
        ["kindDlc"] = new[] { "DLC", "DLC", "DLC", "DLC", "DLC", "DLC" },
        ["noSecure"] = new[] { "The XCI has no secure partition.", "El XCI no tiene partición segura.", "Le XCI n’a pas de partition sécurisée.", "XCI にセキュアパーティションがありません。", "Das XCI hat keine Secure-Partition.", "该 XCI 文件不包含安全分区（Secure Partition）。" },
        ["logDecompressing"] = new[] { "  Decompressing {0}...", "  Descomprimiendo {0}...", "  Décompression de {0}...", "  {0} を解凍中...", "  Entpacke {0}...", "  正在解压 {0}..." },
        ["logNczDone"] = new[] { "    NCZ decompressed ({0} MiB), re-encrypting sections...", "    NCZ descomprimido ({0} MiB), re-cifrando secciones...", "    NCZ décompressé ({0} Mio), rechiffrement des sections...", "    NCZ を解凍しました ({0} MiB)。セクションを再暗号化中...", "    NCZ entpackt ({0} MiB), Abschnitte werden neu verschlüsselt...", "    NCZ 解压完成（{0} MiB），正在重新加密分区..." },
        ["badNcz"] = new[] { "Invalid NCZ: NCZSECTN header missing", "NCZ inválido: falta NCZSECTN", "NCZ invalide : en-tête NCZSECTN manquant", "無効な NCZ: NCZSECTN ヘッダーがありません", "Ungültiges NCZ: NCZSECTN-Header fehlt", "无效的 NCZ 文件：缺少 NCZSECTN 文件头" },
        ["logGame"] = new[] { "Game {0}", "Juego {0}", "Jeu {0}", "ゲーム {0}", "Spiel {0}", "游戏 {0}" },
        ["logPlusUpdate"] = new[] { " + update", " + update", " + mise à jour", " + アップデート", " + Update", " + 更新补丁" },
        ["logExtracting"] = new[] { "  Extracting {0} -> {1}", "  Extrayendo {0} -> {1}", "  Extraction de {0} -> {1}", "  {0} を展開中 -> {1}", "  Extrahiere {0} -> {1}", "  正在提取 {0} -> {1}" },
        ["romfsWithUpdate"] = new[] { "RomFS (update applied)", "RomFS (con update aplicado)", "RomFS (mise à jour appliquée)", "RomFS (アップデート適用済み)", "RomFS (Update angewendet)", "RomFS（已合并更新补丁）" },
        ["updateNoBase"] = new[]
        {
            "[!] Update {0} without base game: only ExeFS is extracted (RomFS needs the base game).",
