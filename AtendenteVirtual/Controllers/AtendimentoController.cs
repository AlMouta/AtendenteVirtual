using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using AtendenteVirtual.Repositories;
using AtendenteVirtual.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Controllers
{
    /// <summary>
    /// Controlador para entrada de dados de atendimento.
    /// </summary>
    public class AtendimentoController
    {
        /// <summary>
        /// Método para executar um atendimento.
        /// </summary>
        public void RealizarAtendimento()
        {
            Console.WriteLine("\nNOVO ATENDIMENTO (SUPORTE DE TI):\n");

            var atendimento = new Atendimento();

            Console.Write("INFORME O SEU NOME.....: ");
            atendimento.NomeUsuario = Console.ReadLine() ?? string.Empty;

            Console.Write("ESCREVA A SUA PERGUNTA.: ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            var atendimentoService = new AtendimentoService();

            atendimento.Resposta = atendimentoService
                .EnviarPergunta(atendimento.NomeUsuario, atendimento.Pergunta);

            Console.WriteLine("\nRESPOSTA: " + atendimento.Resposta);

            Console.Write("\nCOMO DESEJA EXPORTAR ESTES DADOS? (1)XML OU (2)JSON..: ");
            var opcao = Console.ReadLine();

            //Objeto da interface com valor inicial null
            IAtendimentoRepository? atendimentoRepository = null;

            //Estrutura de decisão
            switch (opcao)
            {
                case "1":
                    //POLIMORFISMO!
                    atendimentoRepository = new AtendimentoRepositoryXml();
                    break;

                case "2":
                    //POLIMORFISMO!
                    atendimentoRepository = new AtendimentoRepositoryJson();
                    break;

                default:
                    Console.WriteLine("\nOPÇÃO INVÁLIDA!");
                    return; //finalizar o método
            }

            //Exportar os dados
            atendimentoRepository?.SalvarAtendimento(atendimento);

            Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO!");
        }
    }
}
