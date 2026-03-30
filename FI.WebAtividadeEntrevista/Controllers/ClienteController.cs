using FI.AtividadeEntrevista.BLL;
using WebAtividadeEntrevista.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FI.AtividadeEntrevista.DML;
using System.Diagnostics.Eventing.Reader;

namespace WebAtividadeEntrevista.Controllers
{
    public class ClienteController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Incluir()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Incluir(ClienteModel model)
        {
            BoCliente bo = new BoCliente();

            if (!this.ModelState.IsValid)
            {
                List<string> erros = (from item in ModelState.Values
                                      from error in item.Errors
                                      select error.ErrorMessage).ToList();

                Response.StatusCode = 400;
                return Json(string.Join(Environment.NewLine, erros));
            }


            try
            {
                model.Id = bo.Incluir(new Cliente()
                {
                    CEP = model.CEP,
                    Cidade = model.Cidade,
                    Email = model.Email,
                    Estado = model.Estado,
                    Logradouro = model.Logradouro,
                    Nacionalidade = model.Nacionalidade,
                    Nome = model.Nome,
                    Sobrenome = model.Sobrenome,
                    Telefone = model.Telefone,
                    Cpf = model.Cpf
                });

                List<BeneficiarioModel> beneficiarios = model.Beneficiarios?? new List<BeneficiarioModel>();

                if (!ValidarCpfBeneficiarios(beneficiarios))
                {
                    throw new Exception("Um ou mais CPFs dos beneficiários informados são inválidos.");
                }

                if (beneficiarios.GroupBy(x => x.Cpf).Any(g => g.Count() > 1))
                {
                    throw new Exception("Existem CPFs duplicados na lista de beneficiários.");
                }

                ExcluirBeneficiarios(model.Id);
                IncluirBeneficiarios(model.Beneficiarios, model.Id);

                return Json("Cadastro efetuado com sucesso");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400;
                return Json(ex.Message);
            }

        }

        [HttpPost]
        public JsonResult Alterar(ClienteModel model)
        {
            BoCliente bo = new BoCliente();

            if (!this.ModelState.IsValid)
            {
                List<string> erros = (from item in ModelState.Values
                                      from error in item.Errors
                                      select error.ErrorMessage).ToList();

                Response.StatusCode = 400;
                return Json(string.Join(Environment.NewLine, erros));
            }

            try
            {
                bo.Alterar(new Cliente()
                {
                    Id = model.Id,
                    CEP = model.CEP,
                    Cidade = model.Cidade,
                    Email = model.Email,
                    Estado = model.Estado,
                    Logradouro = model.Logradouro,
                    Nacionalidade = model.Nacionalidade,
                    Nome = model.Nome,
                    Sobrenome = model.Sobrenome,
                    Telefone = model.Telefone,
                    Cpf = model.Cpf
                });

                List<BeneficiarioModel> beneficiarios = model.Beneficiarios ?? new List<BeneficiarioModel>();

                if (!ValidarCpfBeneficiarios(beneficiarios))
                {
                    throw new Exception("Um ou mais CPFs dos beneficiários informados são inválidos.");
                }

                if(beneficiarios.GroupBy(x => x.Cpf).Any(g => g.Count() > 1))
                {
                    throw new Exception("Existem CPFs duplicados na lista de beneficiários.");
                }

                ExcluirBeneficiarios(model.Id);
                IncluirBeneficiarios(beneficiarios, model.Id);

                return Json("Cadastro alterado com sucesso");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400;
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult Alterar(long id)
        {
            BoCliente boCliente = new BoCliente();
            Cliente cliente = boCliente.Consultar(id);
            ClienteModel clienteModel = null;

            if (cliente != null)
            {
                List<BeneficiarioModel> beneficiarios = ListarBeneficiarios(id);

                clienteModel = new ClienteModel()
                {
                    Id = cliente.Id,
                    CEP = cliente.CEP,
                    Cidade = cliente.Cidade,
                    Email = cliente.Email,
                    Estado = cliente.Estado,
                    Logradouro = cliente.Logradouro,
                    Nacionalidade = cliente.Nacionalidade,
                    Nome = cliente.Nome,
                    Sobrenome = cliente.Sobrenome,
                    Telefone = cliente.Telefone,
                    Cpf = cliente.Cpf,
                    Beneficiarios = beneficiarios
                };
            }

            return View(clienteModel);
        }

        [HttpPost]
        public JsonResult ClienteList(int jtStartIndex = 0, int jtPageSize = 0, string jtSorting = null)
        {
            try
            {
                int qtd = 0;
                string campo = string.Empty;
                string crescente = string.Empty;
                string[] array = jtSorting.Split(' ');

                if (array.Length > 0)
                    campo = array[0];

                if (array.Length > 1)
                    crescente = array[1];

                List<Cliente> clientes = new BoCliente().Pesquisa(jtStartIndex, jtPageSize, campo, crescente.Equals("ASC", StringComparison.InvariantCultureIgnoreCase), out qtd);

                //Return result to jTable
                return Json(new { Result = "OK", Records = clientes, TotalRecordCount = qtd });
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        /// <summary>
        /// Lista os beneficiarios associados ao cliente informado
        /// </summary>
        /// <param name="ClienteId">Identificador do CLiente</param>
        /// <returns>Lista de <see cref="BeneficiarioModel"/></returns>
        private List<BeneficiarioModel> ListarBeneficiarios(long ClienteId)
        {
            BoBeneficiario boBeneficiario = new BoBeneficiario();
            List<Beneficiario> beneficiarios = boBeneficiario.Listar(ClienteId);
            List<BeneficiarioModel> beneficiariosModel = new List<BeneficiarioModel>();

            if (beneficiarios != null)
            {
                foreach (var beneficiario in beneficiarios)
                {
                    var x = new BeneficiarioModel()
                    {
                        Id = beneficiario.Id,
                        Nome = beneficiario.Nome,
                        Cpf = beneficiario.Cpf,
                        ClienteId = beneficiario.ClienteId
                    };

                    beneficiariosModel.Add(x);
                }
            }

            return beneficiariosModel;
        }

        /// <summary>
        /// Inclui os beneficiários informados para o cliente especificado.
        /// </summary>
        /// <param name="beneficiarios">Lista de beneficiários a serem incluídos.</param>
        /// <param name="ClienteId">Identificador do cliente.</param>
        private void IncluirBeneficiarios(List<BeneficiarioModel> beneficiarios, long ClienteId)
        {
            BoBeneficiario bo = new BoBeneficiario();

            foreach (var benef in beneficiarios ?? new List<BeneficiarioModel>())
            {
                bo.Incluir(new Beneficiario()
                {
                    Nome = benef.Nome,
                    Cpf = benef.Cpf,
                    ClienteId = ClienteId
                });

            }
        }

        /// <summary>
        /// Exclui os beneficiarios associados ao cliente espeficicado.
        /// </summary>
        /// <param name="ClienteId">Identificador do cliente.</param>
        private void ExcluirBeneficiarios(long ClienteId)
        {
            BoBeneficiario bo = new BoBeneficiario();

            bo.Excluir(ClienteId);
        }

        /// <summary>
        /// Valida os CPFs dos beneficiarios informados.
        /// </summary>
        /// <param name="beneficiarioModels">Lista de beneficiários contando os CPFs a serem validados</param>
        /// <returns><c>true</c> se todos os CPFs forem válidos; caso contrário <c>false</c></returns>
        private bool ValidarCpfBeneficiarios (List<BeneficiarioModel> beneficiarioModels)
        {
            BoBeneficiario bo = new BoBeneficiario();
            List<Beneficiario> beneficiarios = new List<Beneficiario>();

            foreach(var benef in beneficiarioModels)
            {
                beneficiarios.Add(
                    new Beneficiario
                    {
                        Cpf = benef.Cpf
                    }
                );
            }

            return bo.ValidarCpfs(beneficiarios);
        }




    }
}