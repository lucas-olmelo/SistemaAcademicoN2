// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function aplicaFiltroConsultaAvancada() {

    var vId = document.getElementById('Id').value;
    var vTitulo = document.getElementById('Titulo').value;
    var vDescricao = document.getElementById('Descricao').value;
    var vDataEntrega = document.getElementById('DataEntrega').value;
    var vPontuacaoMaxima = document.getElementById('PontuacaoMaxima').value;
    var vCursoID = document.getElementById('CursoID').value;
    var vProfessorID = document.getElementById('ProfessorID').value;

    $.ajax({
        url: "/Tarefa/ObtemDadosConsultaAvancada",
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