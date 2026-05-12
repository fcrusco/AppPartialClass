using AppPartialClass.model;

// Criando usuários para testar o contador
Usuario user1 = new Usuario("Fabio Crusco", "123");
Usuario user2 = new Usuario("João Silva", "456");
Usuario user3 = new Usuario("Pedro Santos", "789");

Console.WriteLine("\n--- Listagem de Usuários ---");
user1.ExibirPerfil();
user2.ExibirPerfil();
user3.ExibirPerfil();