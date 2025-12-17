   using System;

string continuar = "s";
while(continuar == "s"){

 Hero heroi = new Hero();

        Console.WriteLine("Digite o nome do herói:");
        heroi.Name = Console.ReadLine() ?? "";

        Console.WriteLine("Digite a idade do herói:");
        heroi.idade = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Digite o tipo do herói (Guerreiro, Mago, Monge, Ninja):");
        heroi.tipo = Console.ReadLine() ?? "";    

        heroi.ataque();

        Console.WriteLine("Deseja criar outro herói? (s/n)");
        continuar = (Console.ReadLine() ?? "").ToLower();
}
       
class Hero{
    public string Name = "";
    public int idade;
    public string tipo = "";

        public void ataque(){
            string ataque = "";

            if(tipo == "Guerreiro"){
                ataque = "espada";
            } else if (tipo == "Mago"){
                ataque = "magia";
            }else if (tipo == "Monge"){
                ataque = "artes marciais";
            }else if(tipo == "Ninja"){
                ataque = "shuriken";
            }else{
                ataque = "punhos";
            }
            Console.WriteLine($"{Name} atacou com {ataque}");
    }
}
