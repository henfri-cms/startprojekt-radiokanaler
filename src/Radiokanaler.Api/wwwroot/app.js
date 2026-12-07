const radioModelList = document.getElementById("radio-model-list");
const radioModelError = document.getElementById("radio-model-error");

async function loadRadioModels() {
  try {
    const response = await fetch("/api/radiomodels");
    if (!response.ok) {
      throw new Error(`API-anrop misslyckades (${response.status})`);
    }

    const radioModels = await response.json();
    radioModelList.replaceChildren();

    for (const radioModel of radioModels) {
      const item = document.createElement("li");
      item.textContent =
        `${radioModel.name}: ${radioModel.minFrequencyMHz}-${radioModel.maxFrequencyMHz} MHz, ` +
        `max ${radioModel.maxChannels} kanaler`;
      radioModelList.appendChild(item);
    }
  } catch (error) {
    radioModelError.textContent = "Kunde inte hämta radiomodeller.";
  }
}

loadRadioModels();
