using System;
using System.Collections.Generic;

namespace ProvaPOO
{
    [cite_start]// A interface que o documento pediu [cite: 18]
    public interface IManutencao 
    {
        [cite_start]string RealizarManutencao(); [cite: 19]
    }

    [cite_start]// Classe abstrata com os nomes exatos do enunciado [cite: 14, 15]
    public abstract class Veiculo 
    {
        [cite_start]protected string identificacao; [cite: 15]
        [cite_start]protected double capacidadeCarga; [cite: 15]
        [cite_start]protected string tipoCombustivel; [cite: 15]

        public string Identificacao { get => identificacao; set => identificacao = value; } [cite: 16]
        public double CapacidadeCarga { get => capacidadeCarga; set => capacidadeCarga = value; } [cite: 16]
        public string TipoCombustivel { get => tipoCombustivel; set => tipoCombustivel = value; } [cite: 16]

        [cite_start]public abstract string RegistrarEntrega(); [cite: 17]
    }

    [cite_start]// Classe Caminhao herdando e implementando [cite: 21, 24, 25]
    public class Caminhao : Veiculo, IManutencao 
    {
        [cite_start]public override string RegistrarEntrega() => "Entrega de carga pesada registrada."; [cite: 26]
        [cite_start]public string RealizarManutencao() => "Manutenção de motor feita."; [cite: 19]
    }

    [cite_start]// Classe Van herdando e implementando [cite: 22, 24, 25]
    public class Van : Veiculo, IManutencao 
    {
        [cite_start]public override string RegistrarEntrega() => "Entrega urbana rápida registrada."; [cite: 26]
        [cite_start]public string RealizarManutencao() => "Revisão de freios feita."; [cite: 19]
    }

    class Program 
    {
        static void Main() 
        {
            [cite_start]// Lista do tipo Veiculo como pedido [cite: 29]
            [cite_start]List<Veiculo> frota = new List<Veiculo>(); [cite: 29]

            [cite_start]// Instanciando os objetos [cite: 28]
            Caminhao c = new Caminhao { Identificacao = "ABC-123", CapacidadeCarga = 10000, TipoCombustivel = "Diesel" };
            Van v = new Van { Identificacao = "XYZ-789", CapacidadeCarga = 1500, TipoCombustivel = "Flex" };

            frota.Add(c);
            frota.Add(v);

            [cite_start]// Percorrendo a lista e mostrando os resultados [cite: 30]
            foreach (var veiculo in frota) 
            {
                [cite_start]Console.WriteLine("Veiculo: " + veiculo.Identificacao); [cite: 31]
                [cite_start]Console.WriteLine(veiculo.RegistrarEntrega()); [cite: 32]
                
                // Chamando a manutenção (Polimorfismo/Interface)
                if (veiculo is IManutencao m) 
                {
                    [cite_start]Console.WriteLine(m.RealizarManutencao()); [cite: 33]
                }
                Console.WriteLine("-------");
            }
        }
    }
}
