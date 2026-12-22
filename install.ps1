$ErrorActionPreference = 'Stop'
$target = "$env:LOCALAPPDATA/Programs/ThoXmas.CopyPath"
$exe = [IO.Path]::GetFullPath("$target/CopyPath.exe")
$compiler = "$env:windir/Microsoft.NET/Framework/v4.0.30319/csc.exe"
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    & $compiler /nologo /target:winexe "/out:$exe" CopyPath.cs
    if ($LASTEXITCODE) { throw 'Compilation failed' }
    Copy-Item CopyPath.cs -Destination $target -Force
} finally {
    Pop-Location
}

function Register-CopyMenu($type, $verb, $label, $mode, $iconIndex) {
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey(
        ("Software/Classes/$type/shell/ThoXmas.$verb").Replace('/', [char]92))
    $key.SetValue('', $label)
    $key.SetValue('Icon', [IO.Path]::Combine($env:SystemRoot, 'System32', 'shell32.dll') + ",$iconIndex")
    $key.SetValue('MultiSelectModel', 'Player')
    $token = if ($mode -eq 'here') { '%V' } else { '%1' }
    # The final delimiter protects drive roots from command-line quote escaping.
    $key.CreateSubKey('command').SetValue('', '"' + $exe + '" ' + $mode + ' "' + $token + '|"')
    $key.Close()
}

# File path, file name, folder path, folder name, parent path, current path.
$labels = @{
    'zh-Hans' = "复制文件路径", "复制文件名", "复制文件夹路径", "复制文件夹名", "复制父目录路径", "复制此处路径"
    'zh-Hant' = "複製檔案路徑", "複製檔名", "複製資料夾路徑", "複製資料夾名稱", "複製上層資料夾路徑", "複製目前資料夾路徑"
    'en' = "Copy File Path", "Copy File Name", "Copy Folder Path", "Copy Folder Name", "Copy Parent Folder Path", "Copy Current Folder Path"
    'ja' = "ファイルのパスをコピー", "ファイル名をコピー", "フォルダーのパスをコピー", "フォルダー名をコピー", "親フォルダーのパスをコピー", "現在のフォルダーのパスをコピー"
    'ko' = "파일 경로 복사", "파일 이름 복사", "폴더 경로 복사", "폴더 이름 복사", "상위 폴더 경로 복사", "현재 폴더 경로 복사"
    'fr' = "Copier le chemin du fichier", "Copier le nom du fichier", "Copier le chemin du dossier", "Copier le nom du dossier", "Copier le chemin du dossier parent", "Copier le chemin du dossier actuel"
    'de' = "Dateipfad kopieren", "Dateinamen kopieren", "Ordnerpfad kopieren", "Ordnernamen kopieren", "Pfad des übergeordneten Ordners kopieren", "Pfad des aktuellen Ordners kopieren"
    'es' = "Copiar ruta del archivo", "Copiar nombre del archivo", "Copiar ruta de la carpeta", "Copiar nombre de la carpeta", "Copiar ruta de la carpeta superior", "Copiar ruta de la carpeta actual"
    'pt' = "Copiar caminho do arquivo", "Copiar nome do arquivo", "Copiar caminho da pasta", "Copiar nome da pasta", "Copiar caminho da pasta superior", "Copiar caminho da pasta atual"
    'it' = "Copia percorso del file", "Copia nome del file", "Copia percorso della cartella", "Copia nome della cartella", "Copia percorso della cartella superiore", "Copia percorso della cartella corrente"
    'ru' = "Копировать путь к файлу", "Копировать имя файла", "Копировать путь к папке", "Копировать имя папки", "Копировать путь к родительской папке", "Копировать путь к текущей папке"
    'uk' = "Копіювати шлях до файлу", "Копіювати ім’я файлу", "Копіювати шлях до папки", "Копіювати назву папки", "Копіювати шлях до батьківської папки", "Копіювати шлях до поточної папки"
    'pl' = "Kopiuj ścieżkę pliku", "Kopiuj nazwę pliku", "Kopiuj ścieżkę folderu", "Kopiuj nazwę folderu", "Kopiuj ścieżkę folderu nadrzędnego", "Kopiuj ścieżkę bieżącego folderu"
    'nl' = "Bestandspad kopiëren", "Bestandsnaam kopiëren", "Mappad kopiëren", "Mapnaam kopiëren", "Pad van bovenliggende map kopiëren", "Pad van huidige map kopiëren"
    'tr' = "Dosya yolunu kopyala", "Dosya adını kopyala", "Klasör yolunu kopyala", "Klasör adını kopyala", "Üst klasörün yolunu kopyala", "Geçerli klasörün yolunu kopyala"
    'ar' = "نسخ مسار الملف", "نسخ اسم الملف", "نسخ مسار المجلد", "نسخ اسم المجلد", "نسخ مسار المجلد الأصل", "نسخ مسار المجلد الحالي"
    'hi' = "फ़ाइल का पथ कॉपी करें", "फ़ाइल का नाम कॉपी करें", "फ़ोल्डर का पथ कॉपी करें", "फ़ोल्डर का नाम कॉपी करें", "पैरेंट फ़ोल्डर का पथ कॉपी करें", "मौजूदा फ़ोल्डर का पथ कॉपी करें"
    'id' = "Salin jalur file", "Salin nama file", "Salin jalur folder", "Salin nama folder", "Salin jalur folder induk", "Salin jalur folder saat ini"
    'vi' = "Sao chép đường dẫn tệp", "Sao chép tên tệp", "Sao chép đường dẫn thư mục", "Sao chép tên thư mục", "Sao chép đường dẫn thư mục mẹ", "Sao chép đường dẫn thư mục hiện tại"
    'th' = "คัดลอกเส้นทางไฟล์", "คัดลอกชื่อไฟล์", "คัดลอกเส้นทางโฟลเดอร์", "คัดลอกชื่อโฟลเดอร์", "คัดลอกเส้นทางโฟลเดอร์หลัก", "คัดลอกเส้นทางโฟลเดอร์ปัจจุบัน"
}

# PowerShell's host language can differ from the Windows display language.
if (-not ('CopyPath.Native' -as [type])) {
    Add-Type -Namespace CopyPath -Name Native -MemberDefinition '[System.Runtime.InteropServices.DllImport("kernel32.dll")] public static extern ushort GetUserDefaultUILanguage();'
}
try {
    $culture = [cultureinfo]::GetCultureInfo([int][CopyPath.Native]::GetUserDefaultUILanguage())
} catch [System.Globalization.CultureNotFoundException] {
    $culture = [cultureinfo]::InvariantCulture
}
while ($culture.Name -and !$labels.ContainsKey($culture.Name)) {
    $culture = $culture.Parent
}
$language = if ($culture.Name) { $culture.Name } else { 'en' }
$filePath, $fileName, $folderPath, $folderName, $parent, $here = $labels[$language]

Register-CopyMenu '*' CopyPath $filePath path 54
Register-CopyMenu '*' CopyName $fileName name 70
Register-CopyMenu Directory CopyPath $folderPath path 3
Register-CopyMenu Directory CopyName $folderName name 38
foreach ($type in '*', 'Directory') {
    Register-CopyMenu $type CopyParent $parent parent 45
}
Register-CopyMenu 'Directory/Background' CopyPath $here here 260
Write-Host "CopyPath Lite [$language] -> $target"
