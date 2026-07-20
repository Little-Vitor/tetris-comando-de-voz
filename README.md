# Tetris por Comando de Voz

Jogo de Tetris desenvolvido em **Unity**, jogável por teclado/toque ou por **comandos de voz em português** (ex.: "esquerda", "direita", "girar", "derrubar", "cair").

## Como funciona

- `GameController` monta o tabuleiro (`Board`) e instancia a lógica pura do jogo (`Game`), que não depende do Unity/MonoBehaviour.
- Entrada combinada de teclado e toque via `UniversalInput`.
- Reconhecimento de voz via `UnityEngine.Windows.Speech.KeywordRecognizer`, que dispara `OnPhraseRecognized` ao reconhecer uma das frases-chave cadastradas.
- O texto reconhecido é convertido em uma `PlayerAction` (mover, girar, derrubar) e processado no loop de atualização do jogo.

## Comandos de voz disponíveis

- **Durante a partida:** esquerda, direita, girar, derrubar / cair, descer, cima, baixo, iniciar, parar
- **Nos menus:** jogar novamente, retomar, novo jogo, sair

## Stack

- Unity 2022.3.7f1 (ver `ProjectSettings/ProjectVersion.txt`)
- C#
- `UnityEngine.Windows.Speech` para reconhecimento de voz

## Estrutura

```
Assets/Tomino/
├── Script/
│   ├── Model/     Lógica do jogo (Game, Board, Piece) — independente do Unity
│   ├── View/      Componentes visuais (MonoBehaviours)
│   ├── Input/     Entrada de teclado/toque (UniversalInput)
│   ├── Audio/     Efeitos sonoros
│   └── Shared/    Utilitários compartilhados
├── Scene/         Cenas do jogo
├── Prefab/        Prefabs (peças, UI)
├── Sprite/        Assets visuais
├── Sound/ Music/  Áudio
├── Localization/  Textos localizados
└── Test/Editor/   Testes de editor
```

## Como abrir e rodar

1. Instale o [Unity Hub](https://unity.com/download) e, através dele, o Editor na versão **2022.3.7f1** (ou compatível).
2. Abra este diretório como projeto no Unity Hub.
3. Abra a cena principal em `Assets/Tomino/Scene/`.
4. Rode no Editor (Play) ou gere um build para **Windows Standalone/UWP** — o reconhecimento de voz (`UnityEngine.Windows.Speech`) só funciona nessas plataformas.

## Observações

- **Reconhecimento de voz restrito ao Windows:** a API `UnityEngine.Windows.Speech` não está disponível em builds para macOS, Linux ou mobile. Rodar em outra plataforma exigiria trocar para outro SDK de reconhecimento de voz.
- **Correção:** `GameController` reinscrevia o handler de reconhecimento de voz (`OnPhraseRecognized`) a cada fim de partida sem remover a inscrição anterior — cada frase passava a disparar múltiplas vezes após algumas partidas. A inscrição agora ocorre uma única vez, na inicialização.
- **Correção:** o comando de voz "cair" era testado no código mas nunca estava registrado como palavra-chave (só "derrubar" funcionava). Agora "cair" também é reconhecido como sinônimo de "derrubar".
- Este projeto não foi compilado/testado na última revisão porque o Unity Editor não estava instalado no ambiente — foi feita apenas revisão estática do código-fonte. Recomenda-se abrir no Unity Editor e testar antes de considerar 100% validado.

## Licença

[MIT](LICENSE).
