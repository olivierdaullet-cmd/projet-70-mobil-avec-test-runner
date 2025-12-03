using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using System.Reflection;

public class TestEditMode
{
    private LoginUI loginUI;
    private TextField mailField;
    private TextField passField;
    private Label messageErreur;

    private MethodInfo onLoginClicked;

    BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [SetUp]
    public void Setup()
    {
        var go = new GameObject("LoginUITest_Edit");
        loginUI = go.AddComponent<LoginUI>();

        // On crée "à la main" les champs UI
        mailField = new TextField();
        passField = new TextField();
        messageErreur = new Label();

        // On les injecte dans les champs privés du script LoginUI
        var type = typeof(LoginUI);
        type.GetField("mailField", flags).SetValue(loginUI, mailField);
        type.GetField("passField", flags).SetValue(loginUI, passField);
        type.GetField("messageErreur", flags).SetValue(loginUI, messageErreur);

        // On récupère la méthode privée OnLoginClicked
        onLoginClicked = type.GetMethod("OnLoginClicked", flags);
        Assert.NotNull(onLoginClicked, "Méthode OnLoginClicked introuvable (private).");
    }

    [Test]
    public void MauvaisIdentifiants_AfficheErreurEtVideChamps()
    {
        mailField.value = "foo@mail.com";
        passField.value = "wrong";

        // équivaut à cliquer sur le bouton "login"
        onLoginClicked.Invoke(loginUI, null);

        Assert.AreEqual("", mailField.value, "Le champ mail devrait être vidé.");
        Assert.AreEqual("", passField.value, "Le champ mot de passe devrait être vidé.");
        Assert.AreEqual("Mail ou mot de passe incorrect.", messageErreur.text);
        Assert.AreEqual(DisplayStyle.Flex, messageErreur.style.display.value);
    }

    [Test]
    public void BonsIdentifiants_MasqueErreur()
    {
        // On force un message d’erreur visible avant
        messageErreur.style.display = DisplayStyle.Flex;

        mailField.value = "test@mail.com";
        passField.value = "1234";

        onLoginClicked.Invoke(loginUI, null);

        Assert.AreEqual(DisplayStyle.None, messageErreur.style.display.value);
    }
}
