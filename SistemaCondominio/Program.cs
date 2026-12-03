// Ponto de entrada da aplicação (top-level statements):
// instancia o Condominio, injeta no Menu e inicia o loop de interação.
Condominio condominio = new Condominio("Residencial");
Menu menu = new Menu(condominio);
menu.Exibir();
