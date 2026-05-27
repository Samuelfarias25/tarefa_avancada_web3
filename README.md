# Projeto: Reserva Ambiental no Metaverso

**Aluno:** Samuel Azevedo de Farias
**Curso:** Residência em TIC - Web 3.0

## Apresentando o Seu Projeto
Este projeto consiste em uma simulação de Realidade Virtual de um ambiente ao ar livre, contendo elementos da natureza e vida selvagem (árvores, uma cabana, um lobo e um visitante). A cena foi construída utilizando primitivos do Unity e modelos 3D importados, acompanhados de um Skybox temático.

## Contexto e Objetivos
O ambiente representa um espaço de **Educação e Turismo Ambiental** no Metaverso. O objetivo é permitir que estudantes ou turistas virtuais possam visitar uma reserva, observar o cenário e interagir com elementos da fauna e flora de forma segura. A interação desenvolvida (mudança de estado ao clique) simula o "destaque" de um animal ou objeto de estudo quando o usuário foca sua atenção nele.

## Processo de Criação e Dificuldades
O desenvolvimento começou pela configuração do Meta XR SDK para garantir a compatibilidade com dispositivos VR (Android/Meta Quest) e testes via PC. A maior dificuldade foi gerenciar o tempo de entrega e a importação correta dos materiais e texturas dos modelos 3D baixados externamente, garantindo que tudo estivesse otimizado. Para a interação funcional, implementei um script C# simples (`InteracaoSimples.cs`) que utiliza raycasting embutido no motor (OnMouseDown) para permitir testes ágeis diretos pelo Unity Editor, cumprindo a exigência do projeto sem depender do headset o tempo todo.