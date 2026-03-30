using FI.AtividadeEntrevista.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FI.AtividadeEntrevista.BLL
{
    public class BoBeneficiario    {

        /// <summary>
        /// Inclui um novo beneficiário
        /// </summary>
        /// <param name="beneficiario">Objeto do beneficiário</param>
        /// <returns>Id do beneficiario incluído</returns>
        public long Incluir(DML.Beneficiario beneficiario)
        {
            if (!ValidarCpf(beneficiario.Cpf))
            {
                throw new Exception("O CPF do beneficiário informado é inválido.");
            }

            if (VerificarExistencia(beneficiario.Cpf))
            {
                throw new Exception("Já existe um beneficiario cadastrado com este CPF.");
            }


            DAL.DaoBeneficiario cli = new DAL.DaoBeneficiario();
            return cli.Incluir(beneficiario);
        }

        /// <summary>
        /// Exclui um beneficiário
        /// </summary>
        /// <param name="ClienteId">ID do beneficiario a ser excluído</param>
        public void Excluir(long ClienteId)
        {
            DAL.DaoBeneficiario cli = new DAL.DaoBeneficiario();
            cli.Excluir(ClienteId);
        }

        /// <summary>
        /// Lista os beneficiarios
        /// </summary>
        /// <param name="ClienteId">ID do beneficiário</param>
        /// <returns>Listagem de beneficiários</returns>
        public List<DML.Beneficiario> Listar(long ClienteId)
        {
            DAL.DaoBeneficiario cli = new DAL.DaoBeneficiario();
            return cli.Listar(ClienteId);
        }

        /// <summary>
        /// Verifica se já existe um beneficiário cadastrado com o CPF informado
        /// </summary>
        /// <param name="CPF">CPF do beneficiário</param>
        /// <returns><c>true</c> se o beneficiário existir; <c>false</c> caso contrário</returns>

        public bool VerificarExistencia(string CPF)
        {
            DAL.DaoBeneficiario cli = new DAL.DaoBeneficiario();
            return cli.VerificarExistencia(CPF);
        }

        /// <summary>
        /// Valida se todos os CPFs da lista de beneficiários são válidos
        /// </summary>
        /// <param name="beneficiarios">Lista de objetos de beneficiários contando os CPFs a serem validados</param>
        /// <returns><c>true</c> se todos os CPFs forem válidos; caso contrário <c>false</c></returns>

        public bool ValidarCpfs(List<Beneficiario> beneficiarios)        
        {      
            foreach (var benef in beneficiarios)
            {
                if (!ValidarCpf(benef.Cpf))
                {
                    return false;
                } 
            }

            return true;
        }

        /// <summary>
        /// Valida o CPF do beneficiário
        /// </summary>
        /// <param name="cpf">CPF do beneficiário</param>
        /// <returns><c>true</c> se o CPF for válido; <c>false</c> caso contrário</returns>
        private static bool ValidarCpf(string cpf)
        {
            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            cpf = cpf.Trim().Replace(".", "").Replace("-", "");
            if (cpf.Length != 11)
                return false;

            for (int j = 0; j < 10; j++)
                if (j.ToString().PadLeft(11, char.Parse(j.ToString())) == cpf)
                    return false;

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            string digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            digito = digito + resto.ToString();

            return cpf.EndsWith(digito);
        }
    }
}
