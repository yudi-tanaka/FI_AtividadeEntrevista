

$(document).ready(function () {

    $('#formBeneficiario #Cpf').mask('000.000.000-00');

    $('#formCadastro #Cpf').mask('000.000.000-00');
    $('#formCadastro #CEP').mask('00000-000');
    $('#formCadastro #Telefone').mask('(00) 0000-0000');
    

    $("#btnBeneficiarios").on("click", () => {
        $("#modalBeneficiarios").modal("show");
    });

    $('#formBeneficiario').submit(function (e) {
        e.preventDefault();

        var nome = $(this).find("#Nome").val();
        var cpf = $(this).find("#Cpf").val().replace(/\D/g, '');
        var clienteId = $(this).find("#ClienteId").val();

        if (!cpf || !nome) {
            ModalDialog('Atenção', 'Informe o CPF e o Nome do beneficiário.');
            return;
        }

        if (beneficiarios.find(x => x.Cpf == cpf)) {
            ModalDialog('Atenção', 'Cpf já cadastrado ');
            return;
        }

        beneficiarios.push({
            Nome: nome,
            Cpf: cpf,
            ClienteId: clienteId
        });

        limparFormularioBeneficiario();
        renderBeneficiarios();
    });

    if (obj) {
        beneficiarios = obj.Beneficiarios;
    }


    renderBeneficiarios();
});

function limparFormularioBeneficiario() {
    $('#formBeneficiario #Cpf').val('');
    $('#formBeneficiario #Nome').val('');
}

function renderBeneficiarios() {
    var tbody = $('#gridBeneficiarios tbody');
    tbody.empty();

    if (beneficiarios.length === 0) {
        tbody.append('<tr><td colspan="3" class="text-center">Nenhum beneficiário adicionado.</td></tr>');
        return;
    }

    for (var i = 0; i < beneficiarios.length; i++) {
        var item = beneficiarios[i];

        var linha = `
            <tr>
                <td class="cpf">${item.Cpf}</td>
                <td>${item.Nome}</td>
                <td>
                    <button class="btn btn-primary" onclick="alterarBeneficiario(${item.Cpf})">Alterar</button>
                    <button class="btn btn-primary" onclick="excluirBeneficiario(${item.Cpf})">Excluir</button>            
                </td>
            </tr>
        `;

        tbody.append(linha);
    }

    $("#gridBeneficiarios .cpf").mask("000.000.000-00");
}

function excluirBeneficiario(cpf) {
    beneficiarios = beneficiarios.filter(x => x.Cpf != cpf)
    renderBeneficiarios();
}

function alterarBeneficiario(cpf) {
    const beneficiario = beneficiarios.find(x => x.Cpf == cpf);

    $('#formBeneficiario #Cpf').val(beneficiario.Cpf).trigger('input');
    $('#formBeneficiario #Nome').val(beneficiario.Nome);

    beneficiarios = beneficiarios.filter(x => x.Cpf != cpf)
    renderBeneficiarios();
}



