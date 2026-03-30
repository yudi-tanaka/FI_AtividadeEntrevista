using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAtividadeEntrevista.Models
{
    /// <summary>
    /// Classe de Modelo de Beneficiario
    /// </summary>
    public class BeneficiarioModel
    {
        public long Id { get; set; }

        /// <summary>
        /// Nome
        /// </summary>
        [Required]
        public string Nome { get; set; }

        /// <summary>
        /// Cpf
        /// </summary>
        [Required]
        [MaxLength(11)]
        public string Cpf { get; set; }

        /// <summary>
        /// Cliente Id
        /// </summary>        
        public long? ClienteId { get; set; }
    }
}