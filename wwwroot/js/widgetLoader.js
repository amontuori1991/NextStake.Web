function loadMatchWidget(matchId) {
    console.log("Caricamento widget per match ID:", matchId);

    const container = document.querySelector('.match-widget');
    container.innerHTML = '';

    if (!matchId) {
        container.innerHTML = '<p style="text-align: center; margin-top: 50px;">Seleziona una partita per visualizzare i dettagli.</p>';
        return;
    }

    const htmlContent = `
<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>CUSTOM WIDGET</title>
  <style>
    body {
      border: 1px solid black;
      margin: 0;
      padding: 0;
      background-color: #252e40;
      color: white;
    }
  </style>
</head>
<body>
  <div id="wg-api-football-game"
       data-host="v3.football.api-sports.io"
       data-key="9146b11baf44d94af6e14d347213d63a"
       data-id="${matchId}"
       data-theme="dark"
       data-refresh="15"
       data-show-errors="false"
       data-show-logos="true">
  </div>
  <script type="module" src="https://widgets.api-sports.io/2.0.3/widgets.js"></script>
</body>
</html>
    `;

    const iframe = document.createElement('iframe');
    iframe.style.width = '100%';
    iframe.style.height = '500px';
    iframe.style.border = 'none';
    container.appendChild(iframe);

    iframe.contentWindow.document.open();
    iframe.contentWindow.document.write(htmlContent);
    iframe.contentWindow.document.close();
}
