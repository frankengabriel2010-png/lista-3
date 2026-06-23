from pathlib import Path
import shutil

base = Path(r'c:\Users\gabriel_franken\Documents\lista-3\lista-3\Escola')

# Create directories
folders_config = {
    'ControleAcademico': ['Questao1.cs', 'Questao2.cs', 'Questao10.cs'],
    'GestaoRotina': ['Questao3.cs', 'Questao4.cs', 'Questao9.cs'],
    'AnaliseDados': ['Questao5.cs', 'Questao6.cs', 'Questao8.cs'],
    'GerenciadorVendas': ['Questao7.cs']
}

# Create folders if they don't exist
for folder_name in folders_config.keys():
    (base / folder_name).mkdir(exist_ok=True)

# Move files and update namespaces
for folder_name, files in folders_config.items():
    folder_path = base / folder_name
    for file_name in files:
        src = base / 'Questoes' / file_name
        if src.exists():
            dst = folder_path / file_name
            shutil.move(str(src), str(dst))
            # Update namespace
            content = dst.read_text(encoding='utf-8')
            content = content.replace('namespace Escola.Questoes', f'namespace Escola.{folder_name}')
            dst.write_text(content, encoding='utf-8')

# Remove old Questoes folder
questoes_path = base / 'Questoes'
if questoes_path.exists():
    shutil.rmtree(questoes_path)

# Update Menu.cs
menu_path = Path(r'c:\Users\gabriel_franken\Documents\lista-3\lista-3\Menu.cs')
try:
    menu_content = menu_path.read_text(encoding='utf-8')
except UnicodeDecodeError:
    menu_content = menu_path.read_text(encoding='latin-1')
menu_content = menu_content.replace(
    'using Escola.Questoes;',
    'using Escola.ControleAcademico;\nusing Escola.GestaoRotina;\nusing Escola.AnaliseDados;\nusing Escola.GerenciadorVendas;'
)
menu_path.write_text(menu_content, encoding='latin-1')

print('Reorganização completa!')
