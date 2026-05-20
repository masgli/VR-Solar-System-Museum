using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class PlanetInteraction : MonoBehaviour
{
    [Header("Referência ao painel na mão")]
    public GameObject infoPanel;
    public TextMeshProUGUI planetNameText;
    public TextMeshProUGUI planetInfoText;

    [Header("Raycast")]
    public float rayDistance = 1000f;

    void Update()
    {
        // Raycast da câmera/controle pra frente
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            string hitName = hit.collider.gameObject.name;
            PlanetData data = GetPlanetData(hitName);

            if (data != null)
            {
                // Mostra o painel
                infoPanel.SetActive(true);
                planetNameText.text = data.name;
                planetInfoText.text = data.info;
                return;
            }
        }

        // Esconde o painel se não tiver apontando pra nada
        infoPanel.SetActive(false);
    }

    PlanetData GetPlanetData(string name)
    {
        switch (name.ToLower())
        {
            case "sun": return new PlanetData("Sol", "Estrela no centro do sistema solar.\nIdade: 4.6 bilhões de anos\nTemperatura: 5.500°C na superfície\nDiâmetro: 1.392.000 km");
            case "mercury": return new PlanetData("Mercúrio", "Menor planeta do sistema solar.\nDistância do Sol: 57,9 milhões km\nDia: 59 dias terrestres\nTemperatura: -180°C a 430°C");
            case "venus": return new PlanetData("Vênus", "Planeta mais quente do sistema solar.\nDistância do Sol: 108 milhões km\nDia: 243 dias terrestres\nTemperatura: 465°C");
            case "earth": return new PlanetData("Terra", "Nosso lar! Único planeta com vida.\nDistância do Sol: 150 milhões km\nDia: 24 horas\nTemperatura média: 15°C");
            case "mars": return new PlanetData("Marte", "O planeta vermelho.\nDistância do Sol: 228 milhões km\nDia: 24h 37min\nTemperatura: -125°C a 20°C");
            case "jupiter": return new PlanetData("Júpiter", "Maior planeta do sistema solar.\nDistância do Sol: 778 milhões km\nDia: 10 horas\nTem 95 luas conhecidas");
            case "saturn": return new PlanetData("Saturno", "Famoso pelos seus anéis de gelo.\nDistância do Sol: 1,4 bilhões km\nDia: 10,7 horas\nTem 146 luas conhecidas");
            case "uranus": return new PlanetData("Urano", "Gira de lado! Eixo inclinado 98°.\nDistância do Sol: 2,9 bilhões km\nDia: 17,2 horas\nTemperatura: -224°C");
            case "neptune": return new PlanetData("Netuno", "Planeta mais distante do Sol.\nDistância do Sol: 4,5 bilhões km\nDia: 16,1 horas\nVentos de até 2.100 km/h");
            default: return null;
        }
    }
}

public class PlanetData
{
    public string name;
    public string info;
    public PlanetData(string n, string i) { name = n; info = i; }
}