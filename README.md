# MyASUS Gemini Pro - Consulta e Resgate

Ferramenta portatil para verificar elegibilidade e resgatar beneficios Google One/Gemini AI Pro em dispositivos ASUS.

## Caracteristicas

- Verificacao de elegibilidade sem login
- Login via conta ASUS oficial (WebView2)
- Resgate automatico com suporte a auto-snipe
- Token criptografado localmente (DPAPI)
- Interface em Portugues
- Botao de atualizacao integrado

## Como usar

### Instalacao
```cmd
git clone https://github.com/narutojgdr-jpg/myasus-gemini-benefit-tool.git
cd myasus-gemini-benefit-tool
```

### Compilar
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Build-StandaloneLibs.ps1
```

### Atualizar
- Clique no botao **Atualizar** na interface, ou
- Execute `atualizar.bat`

## Requisitos

- Windows 10/11
- .NET Framework 4.8
- .NET 8 SDK (para compilar)
- WebView2 Runtime
- Git (para atualizacoes)

## Estrutura

```
src/
├── AsusApiStandalonePatcher/   # Pre-processador Mono.Cecil
└── GeminiBenefitTool/          # Cliente WPF
    ├── MainWindow.xaml(.cs)    # Interface principal (PT-BR)
    ├── MainWindow.Update.cs    # Botao atualizar
    └── SsoLoginWindow.xaml(.cs)
atualizar.bat                   # Script de atualizacao
```
