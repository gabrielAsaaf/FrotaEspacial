namespace Solid;

class Program
{
    static void Main(string[] args)
    {
        NaveCarga navsCarg = new NaveCarga("PesadUna");
        NaveCombate navsCoomb = new NaveCombate("Caobatente");
        NaveLuxo navsLuxo = new NaveLuxo("Luxisosa9001");
        
        List<NaveEspacial>listNave = new List<NaveEspacial>();
        listNave.Add(navsCarg);
        listNave.Add(navsCoomb);
        listNave.Add(navsLuxo);

        foreach (NaveEspacial n in listNave)
        {
            n.Decolar();
        }
        
        PainelControle painel = new PainelControle();
        painel.NomeFrotas(listNave);
    }
}