[![Open in Codespaces](https://classroom.github.com/assets/launch-codespace-7f7980b617ed060a017424585567c406b6ee15c891e84e1186181d67ecf80aa0.svg)](https://classroom.github.com/open-in-codespaces?assignment_repo_id=14242475)
**(ERASMUS students please see the english version (README_ENG.md) of this document)**

# Inicijalne upute za prijavu 1. projekta iz kolegija Testiranje i kvaliteta programskih proizvoda

Poštovane kolegice i kolege, 

čestitamo vam jer ste uspješno prijavili svoj projektni tim na kolegiju Testiranje i kvaliteta programskih proizvoda, te je za vas automatski kreiran repozitorij koji ćete koristiti za verzioniranje vašega koda, testova, ali i za pisanje dokumentacije.

Ovaj dokument (README.md) predstavlja **osobnu iskaznicu vašeg projekta**. Vaš prvi zadatak je **prijaviti vlastiti projektni prijedlog** na način da ćete prijavu vašeg projekta, sukladno uputama danim u ovom tekstu, napisati upravo u ovaj dokument, umjesto ovoga teksta.

Za upute o sintaksi koju možete koristiti u ovom dokumentu i kod pisanje vaše projektne dokumentacije pogledajte [ovaj link](https://guides.github.com/features/mastering-markdown/).
Sav programski kod i testove je potrebno verzionirati u glavnoj **master** grani i **obvezno** smjestiti u mapu Software. Sve artefakte (npr. slike) koje ćete koristiti u vašoj dokumentaciju obvezno verzionirati u posebnoj grani koja je već kreirana i koja se naziva **master-docs** i smjestiti u mapu Documentation.

Povratnu informaciju na samu prijavu tima i projekta, kao i na završnu predaju ćete od nastavnika dobiti kroz sekciju Discussions (također dostupnu na GitHubu vašeg projekta). A sada, vrijeme je da prijavite vaš projekt. Za prijavu vašeg projektnog prijedloga molimo vas koristite **predložak** koji je naveden u nastavku, a započnite tako da kliknete na *olovku* u desnom gornjem kutu ovoga dokumenta :) 

# Naziv projekta
Fusion

## Model rada na projektu
Nastavak rada na projektu iz kolegija Razvoj programskih proizvoda.

## Opis projekta
Fusion je softver koji korisnicima omogućuje upravljanje projektima što uključuje: kreiranje projektnog tima, dodjelu zadataka članovima projektnog tima, praćenje projektne statistike, generiranje izvještaja, organiziranje sastanaka... Softver je izrađen u sklopu kolegija Razvoj programskih proizvoda. Softver je izrađen u C# i .Netu.

## Projektni tim

Ime i prezime | E-mail adresa (FOI) | JMBAG | Github korisničko ime
------------  | ------------------- | ----- | ---------------------
Petra Hajdarović | phajdarov21@foi.hr | 0016153197 | phajdarov21
Antonio Bernobić | abernobic21@foi.hr | 0016155214 | abernobic21
Karlo Miloš | kmilos21@foi.hr | 0016152280 | kmilos-foi
Nino Lončar | nloncar21@foi.hr | 0016153176 | nloncar-foi

## Specifikacija projekta

Oznaka | Naziv | Kratki opis | 
------ | ----- | ----------- |
F01 | Registracija | Za prvi pristup aplikaciji potrebna je registracija korisnika pomoću e-maila, korisničkog imena i lozinke. Potrebno je potvrditi registraciju sa kodom koji će biti poslan korisniku na mail. |
F02 | Prijava | Nakon što se korisnik registrirao, može se prijaviti u aplikaciju i koristiti sve njezine funkcionalnosti. Da bi se uspješno prijavio, korisnik mora upisati svoju lozinku i svoj e-mail ili korisničko ime. | 
F03 | Upravljanje projektima | Korisnik će moći kreirati novi projekt prilikom čega mora navesti osnovne informacije o istom: naziv, opis, rok. Kreator projekta će isti moći obrisati ili mijenjati podatke o njemu. | 
F04 | Upravljanje projektnim timom | Kreator će projekta u projektni tim moći dodavati druge korisnike na način da ih pronađe po njihovom korisničkom imenu nakon čega oni moraju potvrditi dodavanje u projektni tim. Kreator projekta može i izbacivati članove iz tima. | 
F05 | Upravljanje zadacima vođe projekta |Kreator će projekta moći kreirati nove zadatke unutar projekta te ih dodjeljivati članovima tima.Prilikom kreiranja mora se odrediti naziv, opis, rok završetka te prioritet. Vođa projekta može brisati zadatke. Kreator projekta će moći filtrirati zadatke po završenosti i po vlasništvu zadataka. | 
F06 | Upravljanje zadacima članova tima | Članovi će tima moći vidjeti zadatke koji su im dodijeljeni, pisati komentare vezane uz zadatak te označiti zadatak kao završen. Svaki član tima će moći filtrirati zadatke prema njihovoj završenosti i tome jesu li ti zadaci dodijeljeni njemu. |
F07 |Grafički prikaz podataka o projektu |Korisnik će moći pregledavati generirane grafičke prikaze podataka, npr. stupčasti dijagram prikaz o izvršenosti zadataka. Zadatak može biti u fazi izrade, uspješno završen ili zakašnjeli.| 
F08 | Generiranje pdf dokumenta | Korisnik će moći generirati PDF izvještaj o projektu. Izvještaj će sadržavati naziv projekta, članove tima, datum početka i datum završetka te zadatke iz projekta. | 
F09 | Upravljanje korisničkim profilom | Korisnik će na svome profilu moći mijenjati lozinku te status o tome želi li da ga drugi korisnici mogu dodavati u projektne timove. Na profilu će biti prikazani projekti na kojima je korisnik sudjelovao. | 
F10 | Upravljanje sastancima | Kreator projekta će moći stvoriti sastanak tako što odabere članove tima na projektu.Svaki će korisnik moći vidjeti predstojeće kojih je dio. | 


## Tehnologije i oprema
Github, C#, .Net
