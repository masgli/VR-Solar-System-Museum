using UnityEngine;
using UnityEngine.UI;

public class PlanetInfoManager : MonoBehaviour
{
    public static PlanetInfoManager Instance;

    public GameObject infoPanel;
    public Text titleText;
    public Text infoText;

    void Awake()
    {
        Instance = this;
        infoPanel.SetActive(false);
    }

    public void ShowInfo(string planetName)
    {
        titleText.text = planetName;
        infoText.text = GetInfo(planetName);
        infoPanel.SetActive(true);
    }

    public void HideInfo()
    {
        infoPanel.SetActive(false);
    }

    string GetInfo(string name)
    {
        switch (name)
        {
            case "Mercúrio": return "Tamanho: ~4.880 km\nMenor planeta do Sistema Solar.\nUm ano dura só 88 dias terrestres.\nQuase não tem atmosfera.\n\n★ Curiosidade:\nMesmo sendo o mais perto do Sol, não é o mais quente.";
            case "Vênus": return "Tamanho: ~12.104 km\nParecido em tamanho com a Terra.\nAtmosfera grossa de gás carbônico.\nCéu amarelo com nuvens tóxicas.\n\n★ Curiosidade:\nVênus gira ao contrário dos outros planetas.";
            case "Terra": return "Tamanho: ~12.742 km\nÚnico planeta conhecido com vida.\n70% da superfície é coberta por água.\nAtmosfera perfeita pra respiração.\n\n★ Curiosidade:\nA Terra não é uma esfera perfeita — é achatada nos polos.";
            case "Marte": return "Tamanho: ~6.779 km\nConhecido como Planeta Vermelho.\nMontanhas gigantes e tempestades de areia.\nEstudado pra futura colonização humana.\n\n★ Curiosidade:\nTem o maior vulcão do Sistema Solar: o Olympus Mons.";
            case "Júpiter": return "Tamanho: ~139.820 km\nO maior planeta do Sistema Solar.\nGigante gasoso de hidrogênio.\nPossui dezenas de luas.\n\n★ Curiosidade:\nA Grande Mancha Vermelha é uma tempestade que dura há séculos.";
            case "Saturno": return "Tamanho: ~116.460 km\nFamoso pelos anéis gigantes.\nGigante gasoso.\nAnéis feitos de gelo e pedra.\n\n★ Curiosidade:\nSaturno é tão leve que poderia flutuar na água.";
            case "Urano": return "Tamanho: ~50.724 km\nCor azul-esverdeada pelo gás metano.\nExtremamente frio.\nGira de lado, diferente dos outros.\n\n★ Curiosidade:\nAs estações em Urano podem durar mais de 20 anos.";
            case "Netuno": return "Tamanho: ~49.244 km\nPlaneta mais distante do Sol.\nVentos absurdamente rápidos.\nColoração azul intensa.\n\n★ Curiosidade:\nOs ventos podem passar de 2.000 km/h.";
            case "Sol": return "Estrela no centro do Sistema Solar.\nIdade: 4,6 bilhões de anos.\nTemperatura: 5.500°C na superfície.\nDiâmetro: 1.392.000 km.\n\n★ Curiosidade:\nO Sol representa 99,8% de toda a massa do Sistema Solar.";
            default: return "Informações não disponíveis.";
        }
    }
}