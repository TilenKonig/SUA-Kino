class Film {
  constructor({ naslov, opis, trajanjeMinut, zanrIds = [] }) {
    this.naslov = naslov;
    this.opis = opis;
    this.trajanjeMinut = trajanjeMinut;
    this.zanrIds = zanrIds;
  }
}

module.exports = Film;