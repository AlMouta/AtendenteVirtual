using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Repositories
{
    /// <summary>
    /// Implementação do repositório de atendimentos para exportar JSON
    /// </summary>
    public class AtendimentoRepositoryJson : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            //Serializar os dados do atendimento para o formato JSON
            var json = JsonConvert.SerializeObject(atendimento, Formatting.Indented);

            //Criando o arquivo na máquina local do usuário
            using (var streamWriter = new StreamWriter($"c:\\temp\\atendimento_{atendimento.Id}.json"))
            {
                //Escrever os dados no arquivo
                streamWriter.WriteLine(json);
            }
        }
    }
}
