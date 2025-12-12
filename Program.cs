using Dia_10._12._25;
Questionario questionario = new Questionario();

Console.WriteLine("Digite seu E-mail:");
string Email = Console.ReadLine();

Console.WriteLine("Digite sua senha");
string senha = Console.ReadLine();

int tentativas = 0;
if (Email != "admin@senai.com" || senha != "senai2026")
{
    while (tentativas != 3)
    {
        tentativas++;
        Console.WriteLine("\nAcesso negado tente novamente");

        Console.WriteLine("Digite seu E-mail:");
        Email = Console.ReadLine();

        Console.WriteLine("Digite sua senha");
        senha = Console.ReadLine();
    }
}
else if (senha == "senai2026" || Email == "admin@senai.com")
{
    Console.WriteLine("Acesso permitido");

    Console.WriteLine("Escolha uma destas opções para responder as questões:");
    Console.Write("\n0-Nada ver");
    Console.Write("\n1-Pouco");
    Console.Write("\n2-Parcialmente");
    Console.Write("\n3-Bastante");
    Console.Write("\n4 - Totalmente");

    Console.WriteLine("\n1. Gosto de trabalhar com ferramentas, máquinas ou objetos.");
    questionario.Questões1 = int.Parse(Console.ReadLine());

    Console.WriteLine("2. Prefiro atividades práticas a discussões teóricas.");
    questionario.Questões2 = int.Parse(Console.ReadLine());

    Console.WriteLine("3. Gosto de consertar, montar ou construir coisas.");
    questionario.Questões3 = int.Parse(Console.ReadLine());

    Console.WriteLine("4. Prefiro ambientes organizados e tarefas manuais.");
    questionario.Questões4 = int.Parse(Console.ReadLine());

    Console.WriteLine("5. Gosto de resolver problemas complexos.");
    questionario.Questões5 = int.Parse(Console.ReadLine());

    Console.WriteLine("6. Tenho interesse em ciência, pesquisa ou experimentos.");
    questionario.Questões6 = int.Parse(Console.ReadLine());

    Console.WriteLine("7. Gosto de analisar informações e entender como as coisas funcionam.");
    questionario.Questões7 = int.Parse(Console.ReadLine());

    Console.WriteLine("8. Prefiro atividades que envolvam reflexão e lógica.");
    questionario.Questões8 = int.Parse(Console.ReadLine());

    Console.WriteLine("9. Gosto de criar, desenhar, inventar ou expressar ideias.");
    questionario.Questões9 = int.Parse(Console.ReadLine());

    Console.WriteLine("10. Prefiro atividades com liberdade e sem regras rígidas.");
    questionario.Questões10 = int.Parse(Console.ReadLine());

    Console.WriteLine("11. Gosto de música, artes visuais, escrita ou atuação.");
    questionario.Questões11 = int.Parse(Console.ReadLine());

    Console.WriteLine("12. Sou imaginativo(a) e busco formas diferentes de fazer as coisas.");
    questionario.Questões12 = int.Parse(Console.ReadLine());

    Console.WriteLine("13. Gosto de ajudar, orientar ou cuidar de pessoas.");
    questionario.Questões13 = int.Parse(Console.ReadLine());

    Console.WriteLine("14. Tenho facilidade para ouvir e compreender os outros.");
    questionario.Questões14 = int.Parse(Console.ReadLine());

    Console.WriteLine("15. Prefiro atividades que envolvem ensinar ou apoiar alguém.");
    questionario.Questões15 = int.Parse(Console.ReadLine());

    Console.WriteLine("16. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.");
    questionario.Questões16 = int.Parse(Console.ReadLine());

    Console.WriteLine("17. Gosto de liderar, convencer ou motivar pessoas.");
    questionario.Questões17 = int.Parse(Console.ReadLine());

    Console.WriteLine("18. Tenho iniciativa e gosto de tomar decisões.");
    questionario.Questões18 = int.Parse(Console.ReadLine());

    Console.WriteLine("19. Prefiro desafios que envolvam resultados e metas.");
    questionario.Questões19 = int.Parse(Console.ReadLine());

    Console.WriteLine("20. Gosto de criar projetos e colocar ideias em prática.");
    questionario.Questões20 = int.Parse(Console.ReadLine());

    Console.WriteLine("21. Gosto de organizar, planejar e manter tudo em ordem.");
    questionario.Questões21 = int.Parse(Console.ReadLine());

    Console.WriteLine("22. Prefiro atividades com regras claras e rotina.");
    questionario.Questões22 = int.Parse(Console.ReadLine());

    Console.WriteLine("23. Gosto de trabalhar com documentos, tabelas ou registros.");
    questionario.Questões23 = int.Parse(Console.ReadLine());

    Console.WriteLine("24. Sou detalhista e cuidadoso(a) com informações.");
    questionario.Questões24 = int.Parse(Console.ReadLine());

    int realista = questionario.Realista();
    int investigativo = questionario.Investigativo();
    int artistico = questionario.Artistico();
    int social = questionario.Social();
    int empreendedor = questionario.Empreendedor();
    int convencional = questionario.Convencional();

    int maior = realista;
    string nomeMaior = "Realista";

    if (investigativo > maior)
    {
        maior = investigativo;
        nomeMaior = "Investigativo";
    }
    if (artistico > maior)
    {
        maior = artistico;
        nomeMaior = "Artístico";
    }
    if (social > maior)
    {
        maior = social;
        nomeMaior = "Social";
    }
    if (empreendedor > maior)
    {
        maior = empreendedor;
        nomeMaior = "Empreendedor";
    }
    if (convencional > maior)
    {
        maior = convencional;
        nomeMaior = "Convencional";
    }

    RIASEC riasec = new RIASEC();

    Console.WriteLine($"\nSua maior área do RIASEC é: {nomeMaior}");
    Console.WriteLine($"Pontuação: {maior}");

    if (nomeMaior == "Realista")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.realista());
    }
    else if (nomeMaior == "Investigativo")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.investigativo());
    }
    else if (nomeMaior == "Artístico")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.artistico());
    }
    else if (nomeMaior == "Social")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.social());
    }
    else if (nomeMaior == "Empreendedor")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.empreendedor());
    }
    else if (nomeMaior == "Convencional")
    {
        Console.WriteLine("\nÁreas recomendadas: " + riasec.convencional());
    }

}