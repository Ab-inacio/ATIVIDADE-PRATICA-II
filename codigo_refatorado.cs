using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
	static void Main()
	{
		Dictionary<string, Dictionary<string, object>> exercicios =
		            new Dictionary<string, Dictionary<string, object>>();

		int opcao;

		do
		{
			ExibirMenu();
			opcao = LerOpcaoMenu();

			Console.WriteLine();

			switch (opcao)
			{
			case 1:
				AdicionarExercicio(exercicios);
				break;

			case 2:
				ListarExercicios(exercicios);
				break;

			case 3:
				BuscarExercicio(exercicios);
				break;

			case 4:
				FiltrarPorGrupo(exercicios);
				break;

			case 5:
				CalcularCargaTotal(exercicios);
				break;

			case 6:
				ExibirMaisPesado(exercicios);
				break;

			case 7:
				RemoverExercicio(exercicios);
				break;

			case 0:
				Console.WriteLine("Encerrando...");
				break;

			default:
				Console.WriteLine("OpC'C#o invC!lida.");
				break;
			}

			Console.WriteLine();

		} while (opcao != 0);
	}

	static void ExibirMenu()
	{
		Console.WriteLine("1 - Adicionar exercC-cio");
		Console.WriteLine("2 - Listar exercC-cios");
		Console.WriteLine("3 - Buscar exercC-cio");
		Console.WriteLine("4 - Filtrar por grupo muscular");
		Console.WriteLine("5 - Carga total");
		Console.WriteLine("6 - ExercC-cio mais pesado");
		Console.WriteLine("7 - Remover exercC-cio");
		Console.WriteLine("0 - Sair");
		Console.Write("OpC'C#o: ");
	}

	static int LerOpcaoMenu()
	{
		int op;
		while (!int.TryParse(Console.ReadLine(), out op))
		{
			Console.Write("Digite um nC:mero vC!lido: ");
		}
		return op;
	}

	static void AdicionarExercicio(Dictionary<string, Dictionary<string, object>> ex)
	{
		string nome;
		do
		{
			Console.Write("Nome: ");
			nome = Console.ReadLine()?.Trim() ?? "";

		} while (string.IsNullOrWhiteSpace(nome));

		if (ex.ContainsKey(nome))
		{
			Console.WriteLine("ExercC-cio jC! existe.");
			return;
		}

		string grupo;
		do
		{
			Console.Write("Grupo muscular: ");
			grupo = Console.ReadLine()?.Trim() ?? "";

		} while (string.IsNullOrWhiteSpace(grupo));

		double carga;
		Console.Write("Carga (kg): ");
		while (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
		{
			Console.Write("Carga invC!lida. Digite novamente: ");
		}

		int reps;
		Console.Write("RepetiC'C5es: ");
		while (!int.TryParse(Console.ReadLine(), out reps) || reps < 1)
		{
			Console.Write("RepetiC'C5es invC!lidas. Digite novamente: ");
		}
		ex[nome] = new Dictionary<string, object>
		{
			{ "grupo", grupo },
			{ "carga", carga },
			{ "repeticoes", reps }
		};

		Console.WriteLine("Adicionado!");
	}

	static void ListarExercicios(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		foreach (var item in ex)
		{
			Console.WriteLine($"{item.Key} - {item.Value["grupo"]} - {item.Value["carga"]} kg - {item.Value["repeticoes"]} reps");
		}
	}

	static void BuscarExercicio(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		Console.Write("Nome: ");
		string nome = Console.ReadLine()?.Trim() ?? "";

		if (!ex.ContainsKey(nome))
		{
			Console.WriteLine("NC#o encontrado.");
			return;
		}

		var e = ex[nome];

		Console.WriteLine($"{nome} - {e["grupo"]} - {e["carga"]} kg - {e["repeticoes"]} reps");
	}

	static void FiltrarPorGrupo(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		Console.Write("Grupo: ");
		string grupo = Console.ReadLine()?.Trim() ?? "";

		var filtrados = ex
		                .Where(x => x.Value["grupo"].ToString()
		                       .Equals(grupo, StringComparison.OrdinalIgnoreCase));

		if (!filtrados.Any())
		{
			Console.WriteLine("Nenhum encontrado.");
			return;
		}

		foreach (var item in filtrados)
		{
			Console.WriteLine(item.Key);
		}
	}

	static void CalcularCargaTotal(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		double total = ex.Sum(x => Convert.ToDouble(x.Value["carga"]));

		Console.WriteLine($"Total: {total} kg");
	}

	static void ExibirMaisPesado(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		var maior = ex.OrderByDescending(x => Convert.ToDouble(x.Value["carga"]))
		            .First();

		Console.WriteLine($"Mais pesado: {maior.Key} - {maior.Value["carga"]} kg");
	}

	static void RemoverExercicio(Dictionary<string, Dictionary<string, object>> ex)
	{
		if (ex.Count == 0)
		{
			Console.WriteLine("Lista vazia.");
			return;
		}

		Console.Write("Nome para remover: ");
		string nome = Console.ReadLine()?.Trim() ?? "";

		if (!ex.Remove(nome))
		{
			Console.WriteLine("NC#o encontrado.");
			return;
		}

		Console.WriteLine("Removido!");
	}
}