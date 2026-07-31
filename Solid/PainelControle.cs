namespace Solid;

public class PainelControle
{
    public PainelControle()
    {
    }
    
    public void NomeFrotas(List<NaveEspacial>  lista)
    {
        foreach (var nav in lista)
        {
            Console.WriteLine("Nome da Nave: " + nav.Nome);
            Console.WriteLine("Nivel de combustivel: " + nav.NivelCombustivel());
        }
    }
}