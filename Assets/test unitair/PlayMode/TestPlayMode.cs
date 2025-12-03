using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using System.Reflection;

public class TestPlayMode
{
    private LoginUI loginUI;
    private TextField mailField;
    private TextField passField;
    private Label messageErreur;

    private MethodInfo onLoginClicked;
    BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [UnitySetUp]
    public IEnumerator Setup()
    {
        var go = new GameObject("LoginUITest_Play");
        loginUI = go.AddComponent<LoginUI>();

        mailField = new TextField();
        passField = new TextField();
        messageErreur = new Label();

        var type = typeof(LoginUI);
        type.GetField("mailField", flags).SetValue(loginUI, mailField);
        type.GetField("passField", flags).SetValue(loginUI, passField);
        type.GetField("messageErreur", flags).SetValue(loginUI, messageErreur);

        onLoginClicked = type.GetMethod("OnLoginClicked", flags);
        Assert.NotNull(onLoginClicked, "Méthode OnLoginClicked introuvable (private).");

        yield return null;
    }

    [UnityTest]
    public IEnumerator PlayMode_MauvaisIdentifiants_AfficheErreur()
    {
        mailField.value = "foo@mail.com";
        passField.value = "wrong";

        onLoginClicked.Invoke(loginUI, null);

        yield return null;

        Assert.AreEqual("Mail ou mot de passe incorrect.", messageErreur.text);
        Assert.AreEqual(DisplayStyle.Flex, messageErreur.style.display.value);
    }

    [UnityTest]
    public IEnumerator PlayMode_BonsIdentifiants_MasqueErreur()
    {
        messageErreur.style.display = DisplayStyle.Flex;

        mailField.value = "test@mail.com";
        passField.value = "1234";

        onLoginClicked.Invoke(loginUI, null);

        yield return null;

        Assert.AreEqual(DisplayStyle.None, messageErreur.style.display.value);
    }
}
