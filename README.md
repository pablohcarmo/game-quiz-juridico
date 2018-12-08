# Quiz Jurídico

Quiz educacional desenvolvido por **Pablo Henrique de Souza Carmo** para a apresentação do Trabalho de Conclusão de Curso (TCC) da minha irmã no curso **Técnico Jurídico da ETEC Jorge Street, em São Caetano do Sul (SP)**. É um projeto de autoria própria, criado com Unity e C# em 2018.

## Sobre o quiz

O projeto apresenta perguntas de **múltipla escolha**, com até cinco alternativas, tempo limitado por questão e uma tela de resultado. O conteúdo encontrado nas cenas aborda principalmente **segurança da informação**, incluindo ransomware, formas de infecção e o Marco Civil da Internet. A cena `T2` também contém uma questão de história do Brasil sobre o ciclo do ouro; o conteúdo preservado mistura temas e trechos de preparação das perguntas.

O participante seleciona um modo, responde às questões pelos botões da interface e acompanha uma barra de tempo. Ao responder ou quando o tempo termina, o jogo avança para a próxima pergunta. Ao final, apresenta o número de acertos e mensagens de resultado, incluindo uma indicação de prêmio quando são registrados quatro acertos.

## Implementação

- Perguntas, alternativas e respostas corretas configuradas em arrays no Inspector.
- Interface com Unity UI (uGUI), textos e botões.
- Temporizador por pergunta com barra visual.
- Cálculo de nota proporcional aos acertos e armazenamento local com `PlayerPrefs`.
- Navegação entre menu, seleção de modo, perguntas, créditos e resultado.
- Movimento de textura para o fundo.

O código representa a implementação da época. A seleção de modo limpa os dados de `PlayerPrefs`; além disso, existem diferenças entre as chaves usadas para salvar e consultar o modo. A tela de resultado assume quatro questões. Esses detalhes devem ser revisados antes de ampliar os modos ou alterar a quantidade de perguntas.

## Como abrir e jogar

1. Abra a pasta do projeto em uma versão compatível da Unity.
2. Em **File > Build Settings**, adicione e habilite as cenas de `Assets/Scenes/`, mantendo `principal` como primeira cena.
3. Abra `principal.unity` e entre no modo Play.
4. Use os botões da interface para selecionar o modo e responder.

As cenas disponíveis são `principal`, `modoJogo`, `mapa`, `T1`, `T2`, `notaFinal` e `creditos`. Os modos configurados devem apontar para cenas existentes: o script forma o nome da cena com `T` seguido do índice selecionado.

O projeto utiliza APIs antigas, como `Application.LoadLevel`. A compatibilidade com versões atuais da Unity e o fluxo completo de execução não foram validados nesta preparação.

## Estrutura

- `Assets/Scripts/`: perguntas, modos, navegação, resultado e fundo.
- `Assets/Scenes/`: menus, questões, créditos e resultado.
- `Assets/Layout/`: imagens de fundo e elementos da interface.
- `Assets/Fonts/`: fontes utilizadas pela interface.
- `Assets/Prefab/` e `Assets/Materials/`: objetos reutilizáveis e materiais.
- `ProjectSettings/`: configurações da Unity.

O `.gitignore` exclui caches, builds e arquivos gerados pelas IDEs. Os arquivos `.meta` devem ser preservados para manter as referências entre os recursos.

## Autoria e licença

Este projeto foi desenvolvido para uma apresentação acadêmica independente e não está relacionado ao curso Aprenda Unity.

A licença [MIT](LICENSE) cobre somente o código C# original de minha autoria em `Assets/Scripts/`. Fontes e imagens não estão incluídas nessa licença.

As fontes contêm avisos de Ghettoshark, Imagex, Kimberly Geswein e OmegaPC777, com restrições específicas, incluindo uso pessoal e não comercial. A procedência e as permissões das imagens não foram confirmadas. As referências e limitações estão detalhadas no `LICENSE`; a disponibilização dos arquivos não concede autorização para reutilizar materiais de terceiros.
