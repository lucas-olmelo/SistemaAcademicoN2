function buscaTarefasEAlunos() {
    var valor1 = $("#CursoID").val();

    var linkAPI = '/Home/BuscaTarefasAjax?cursoID=' + valor1;
    $.ajax({
        url: linkAPI,
        success: function (dados) {
            document.getElementById("TarefaId").innerHTML = '';
            $.each(dados, function (i, item) {
                $('#TarefaId').append($('<option></option>').val(item.value).html(item.text));
            });
            $('#tabelaAtribuicoes tbody').empty();
            $('#blocoAtribuicoes').hide();
        }
    });

    var linkAPI2 = '/Home/BuscaAlunosAjax?cursoID=' + valor1;
    $.ajax({
        url: linkAPI2,
        success: function (dados) {
            $('#AlunoId').empty();
            $.each(dados, function (i, item) {
                $('#AlunoId').append(
                    $('<option></option>')
                        .val(item.value)
                        .html(item.text)
                        .attr('data-ra', item.ra)
                );
            });
        }
    });
};

function adicionarAluno() {
    const selectAluno = document.getElementById("AlunoId");

    const alunoId = selectAluno.value;

    // Validação: garante que um aluno válido foi selecionado
    if (!alunoId || alunoId === "0") {
        alert("Selecione um aluno antes de adicionar.");
        return;
    }

    // 2. Verifica se o aluno já está na tabela (evita duplicidade)
    const inputsExistentes = document.querySelectorAll("#tabelaAtribuicoes input[name$='.AlunoId']");
    for (let input of inputsExistentes) {
        if (input.value === alunoId) {
            alert("Este aluno já foi adicionado à lista.");
            return;
        }
    }

    const opcaoSelecionada = selectAluno.options[selectAluno.selectedIndex];
    const nomeAluno = opcaoSelecionada.text;
    const ra = opcaoSelecionada.dataset.ra || "-";

    // 4. Descobre o próximo índice da lista com base na quantidade atual de linhas
    const tbody = document.querySelector("#tabelaAtribuicoes tbody");
    const indice = tbody.rows.length;

    // 5. Cria a nova linha <tr> com os inputs ocultos para o Model Binding do C#
    const novaLinha = document.createElement("tr");
    novaLinha.innerHTML = `
        <td>
            <button type="button" class="btn btn-danger btn-sm" onclick="removerAluno(this)">
                Remover
            </button>
        </td>
        <td>
            ${ra}
            <input type="hidden" name="Itens[${indice}].AlunoId" value="${alunoId}" />
            <input type="hidden" name="Itens[${indice}].RA" value="${ra}" />
            <input type="hidden" name="Itens[${indice}].NomeAluno" value="${nomeAluno}" />
        </td>
        <td>${nomeAluno}</td>
        <td>
            <span class="badge bg-warning text-dark">Pendente</span>
            <input type="hidden" name="Itens[${indice}].Status" value="Pendente" />
        </td>
    `;

    tbody.appendChild(novaLinha);

    if (tbody.rows.length > 0) {
        $('#blocoAtribuicoes').show();
    }

    // Reseta o select para o estado inicial
    selectAluno.selectedIndex = 0;
};

// Função complementar para remover a linha e reindexar os inputs (evita quebra no POST)
function removerAluno(botao) {
    const linha = botao.closest("tr");
    const tbody = document.querySelector("#tabelaAtribuicoes tbody");
    linha.remove();

    // Reorganiza os índices [0], [1], [2]... de todas as linhas restantes
    Array.from(tbody.rows).forEach((tr, novoIndice) => {
        const inputs = tr.querySelectorAll("input[type='hidden']");
        inputs.forEach(input => {
            input.name = input.name.replace(/Itens\[\d+\]/, `Itens[${novoIndice}]`);
        });
    });

    if (tbody.rows.length === 0) {
        $('#blocoAtribuicoes').hide();
    }
}

function adicionarTodosAlunos() {
    const selectAluno = document.getElementById("AlunoId");
    const tbody = document.querySelector("#tabelaAtribuicoes tbody");

    // Verifica se há alunos carregados no select (além da opção "Selecione um aluno...")
    if (!selectAluno || selectAluno.options.length <= 1) {
        alert("Não há alunos disponíveis para este curso.");
        return;
    }

    // Coleta os IDs dos alunos que já estão na tabela para não duplicar
    const idsJaAdicionados = new Set();
    const inputsExistentes = document.querySelectorAll("#tabelaAtribuicoes input[name$='.AlunoId']");
    inputsExistentes.forEach(input => idsJaAdicionados.add(input.value));

    let adicionadosAgora = 0;

    // Percorre todas as opções do select
    Array.from(selectAluno.options).forEach(opcao => {
        const alunoId = opcao.value;

        // Ignora a opção padrão ("0") e alunos que já estão na grade
        if (!alunoId || alunoId === "0" || idsJaAdicionados.has(alunoId)) {
            return;
        }

        const nomeAluno = opcao.text;
        const ra = opcao.dataset.ra || "-";
        const indice = tbody.rows.length;

        const novaLinha = document.createElement("tr");
        novaLinha.innerHTML = `
            <td>
                <button type="button" class="btn btn-danger btn-sm" onclick="removerAluno(this)">
                    Remover
                </button>
            </td>
            <td>
                ${ra}
                <input type="hidden" name="Itens[${indice}].AlunoId" value="${alunoId}" />
                <input type="hidden" name="Itens[${indice}].RA" value="${ra}" />
                <input type="hidden" name="Itens[${indice}].NomeAluno" value="${nomeAluno}" />
            </td>
            <td>${nomeAluno}</td>
            <td>
                <span class="badge bg-warning text-dark">Pendente</span>
                <input type="hidden" name="Itens[${indice}].Status" value="Pendente" />
            </td>
        `;

        tbody.appendChild(novaLinha);
        idsJaAdicionados.add(alunoId);
        adicionadosAgora++;
    });

    if (adicionadosAgora === 0) {
        alert("Todos os alunos deste curso já foram adicionados à lista.");
    }

    if (tbody.rows.length > 0) {
        $('#blocoAtribuicoes').show();
    }

    selectAluno.selectedIndex = 0;
}

function aplicaFiltroConsultaAvancada() {

    var vId = document.getElementById('Id').value;
    var vTitulo = document.getElementById('Titulo').value;
    var vDescricao = document.getElementById('Descricao').value;
    var vDataEntrega = document.getElementById('DataEntrega').value;
    var vPontuacaoMaxima = document.getElementById('PontuacaoMaxima').value;
    var vCursoID = document.getElementById('CursoID').value;
    var vProfessorID = document.getElementById('ProfessorID').value;

    $.ajax({
        url: document.getElementById('areaFiltro').dataset.url,   // definido pela controller em ViewBag.UrlConsulta
        data: {
            id: vId,
            titulo: vTitulo,
            descricao: vDescricao,
            dataEntrega: vDataEntrega,
            pontuacaoMaxima: vPontuacaoMaxima,
            cursoID: vCursoID,
            professorID: vProfessorID
        },
        success: function (dados) {
            if (dados.erro != undefined) {
                alert(dados.msg);
            }
            else {
                document.getElementById('resultadoConsulta').innerHTML = dados;
            }
        },
    });

}