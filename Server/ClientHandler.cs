using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SistemskeOperacije.GradSO;
using SistemskeOperacije.KlijentSO;
using SistemskeOperacije.RadniOdnosSO;
using SistemskeOperacije.UgovorSO;
using SistemskeOperacije.VoziloSO;
using SistemskeOperacije.Zaposleni;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace Server
{
    public class ClientHandler
    {
        Socket klijentskiSocket;
        NetworkStream stream;
        StreamWriter writer;
        StreamReader reader;
        List<ClientHandler> handlers;
        bool flag;

        public ClientHandler(Socket klijent,List<ClientHandler>handlers)
        {
            klijentskiSocket = klijent;
            this.handlers = handlers;
            stream= new NetworkStream(klijentskiSocket);
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true;
            flag = true;
        }

        public void HandleRequest()
        {
            try
            {
                while (flag)
                {
                    Zahtev korisnickiZahtev = JsonSerializer.Deserialize<Zahtev>(reader.ReadLine());
                    Odgovor o=kreirajOdgovor(korisnickiZahtev);
                    writer.WriteLine(JsonSerializer.Serialize(o));

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Puklo u handleRequestu"+ex.Message);
            }
        }


        public Odgovor kreirajOdgovor(Zahtev z)
        {
            Odgovor odgovor = new Odgovor();
            switch (z.Operacija) {

                case Operacija.PrijaviZaposleni:
                    JsonElement jsonElement = (JsonElement)z.Podaci;
                    Zaposleni login = JsonSerializer.Deserialize<Zaposleni>(jsonElement.GetRawText());
                    SOPrijaviZaposleni prijavi = new SOPrijaviZaposleni();
                    prijavi.IzvrsiSO(login);
                    if (prijavi.Result != null)
                    {
                        odgovor.Podaci = prijavi.Result;
                        odgovor.Flag = true;
                        odgovor.Poruka = "Korisnicki email i sifra su ispravni";
                    } else
                    {

                        odgovor.Flag = false;
                        odgovor.Poruka = "Neuspešna prijava – proveri korisničko ime i lozinku.";
                    }

                    break;

                case Operacija.VratiGradove:
                    SOUcitajGradove so = new SOUcitajGradove();
                    so.IzvrsiSO(null);
                    odgovor.Flag = true;
                    odgovor.Podaci = so.Result;
                    break;
                case Operacija.UbaciKlijenta:
                    JsonElement klijentElement = (JsonElement)z.Podaci;
                    Klijent zaCuvanje = JsonSerializer.Deserialize<Klijent>(klijentElement.GetRawText());
                    SOUbaciKlijenta soKlijent = new SOUbaciKlijenta();
                    soKlijent.IzvrsiSO(zaCuvanje);
                    odgovor.Podaci = zaCuvanje.idKlijent;
                    if (odgovor.Podaci != null)
                    {
                        odgovor.Flag = true;
                        odgovor.Poruka = "Sistem je zapamtio klijenta";
                    } else
                    {
                        odgovor.Flag = false;
                        odgovor.Poruka = "Sistem ne moze da zapamti klijenta";
                    }
                   
                    break;
                case Operacija.UcitajKlijente:
                    var soUcitajSveKlijente = new SOUcitajSveKlijente();
                    soUcitajSveKlijente.IzvrsiSO(null);
                    odgovor.Podaci = soUcitajSveKlijente.Result;
                    
                    odgovor.Flag = true;
                    break;
                case Operacija.IzmeniKlijenta:
                    JsonElement updateKlijent=(JsonElement)z.Podaci;
                    Klijent k=JsonSerializer.Deserialize<Klijent>(updateKlijent.GetRawText());
                    var izmeniSO = new SOIzmeniKlijenta();
                    izmeniSO.IzvrsiSO(k);
                    if (izmeniSO.Rez != 0)
                    {

                    odgovor.Flag = true;
                    odgovor.Poruka = "Sistem je zapamtio klijenta";
                    }
                    else
                    {
                        odgovor.Flag = false;
                        odgovor.Poruka = "Sistem ne moze da zapamti klijenta";
                    }

                    break;
                case Operacija.IzbrisiKlijenta:
                    JsonElement delete=(JsonElement)z.Podaci;
                    Klijent zaBrisanje=JsonSerializer.Deserialize<Klijent>(delete.GetRawText());
                    var soIzbr = new SOIzbrisiKlijenta();
                    soIzbr.IzvrsiSO(zaBrisanje);
                    if (soIzbr.idKlijenta == 0)
                    {
                        odgovor.Poruka = "Sistem ne moze da obrise klijenta";
                        odgovor.Flag = false;
                    }else
                    {
                        odgovor.Poruka = "Sistem je obrisao klijenta";
                        odgovor.Flag = true;
                    }

                    
                    break;
                case Operacija.UbaciRadniOdnos:
                    JsonElement ro = (JsonElement)z.Podaci;
                    RadniOdnos zaUbacivanje=JsonSerializer.Deserialize<RadniOdnos>(ro.GetRawText());
                    var soRadni= new SOUbaciRadniOdnos();
                    soRadni.IzvrsiSO(zaUbacivanje);

                    if (soRadni.idRadniOdnos != 0)
                    {
                        odgovor.Flag = true;
                        odgovor.Poruka = "Sistem ne moze da zapamti radni odnos";
                    }
                    else{
                    odgovor.Flag=false;
                    odgovor.Poruka = "Doslo je do greske prilikom dodavanja Radnog odnosa";

                    }
                    break;

                case Operacija.PretraziKlijenta:
                    JsonElement kk= (JsonElement)z.Podaci;
                    Klijent zaPretragu=JsonSerializer.Deserialize<Klijent>(kk.GetRawText());
                    var pr = new SOPretraziKlijenta();
                    pr.IzvrsiSO(zaPretragu);
                    List<Klijent>pomocna= pr.filter.Cast<Klijent>().ToList();
                    if (pomocna.Count > 0)
                    {
                    odgovor.Podaci = pr.filter.Cast<Klijent>().ToList(); 
                    odgovor.Flag= true;
                        odgovor.Poruka = "Sistem je pronasao klijenta po zadatim kriterijumima";
                    }
                    else
                    {
                        odgovor.Podaci = pr.filter.Cast<Klijent>().ToList();
                        odgovor.Flag = false;
                        odgovor.Poruka = "Sistem ne moze da nadje klijenta po zadatim kriterijumima";
                    }
                    
                    break;
                case Operacija.UcitajVozila:
                    SOUcitajVozila soV= new SOUcitajVozila();
                    soV.IzvrsiSO(null);
                    odgovor.Flag = true;
                    odgovor.Podaci = soV.Rez;
                    break;
                case Operacija.UbaciUgovor:
                    JsonElement ug= (JsonElement)z.Podaci;
                    Ugovor zaDodavanje=JsonSerializer.Deserialize<Ugovor>(ug.GetRawText());
                     var soUg= new SOUbaciUgovor();
                    soUg.IzvrsiSO(zaDodavanje);
                    if (soUg.Rez != 0)
                    {
                    odgovor.Flag = true;
                        odgovor.Poruka = "Sistem je uspeo da zapamti ugovor";
                    }
                    else//sistem je uspeo da zapamti ugovor
                    {
                        odgovor.Flag = false;
                        odgovor.Poruka = "Sistem nе može da zapamti ugovor";
                    }
                    break;
                case Operacija.UcitajUgovore:
                    var soUgUcitaj= new SOUcitajUgovore();
                    soUgUcitaj.IzvrsiSO(null);
                    odgovor.Podaci=soUgUcitaj.Rez;
                    odgovor.Flag = true;
                    break;
                case Operacija.ObrisiUgovor:
                    JsonElement jsonUgovor= (JsonElement)z.Podaci;
                    Ugovor u=JsonSerializer.Deserialize<Ugovor>(jsonUgovor.GetRawText());
                    var soBrisiUgovor= new SOObrisiUgovor();
                    soBrisiUgovor.IzvrsiSO(u);
                    if (soBrisiUgovor.Rez != 0)
                    {
                    odgovor.Flag=true;

                    }else
                    {
                        odgovor.Flag = false;
                    }
                    break;
                
                
                case Operacija.IzmeniUgovor:
                    JsonElement ugovor=(JsonElement)z.Podaci;
                    Ugovor zaUpadte=JsonSerializer.Deserialize<Ugovor>(ugovor.GetRawText());
                    var soUgovor= new SOIzmeniUgovor();
                    soUgovor.IzvrsiSO(zaUpadte);
                    if (soUgovor.Rez != 0)
                    {
                    odgovor.Flag =true;
                        odgovor.Poruka = "Sistem je zapamtio ugovor!";
                        //Sistem je zapamtio ugovor!
                    }
                    else
                    {
                        odgovor.Flag = false;
                        odgovor.Poruka = "Sistem ne može da zapamti ugovor!";
                    }
                    break;
                case Operacija.PretraziUgovor:
                    JsonElement ugovorS= (JsonElement)z.Podaci;
                    Ugovor zaFilter=JsonSerializer.Deserialize<Ugovor>(ugovorS.GetRawText());
                    var soPretraziUgovor= new SOPretraziUgovor();
                    soPretraziUgovor.IzvrsiSO(zaFilter);
                    List<Ugovor>pomocnaLista=soPretraziUgovor.Result;
                    if (pomocnaLista.Count > 0)
                    {
                        odgovor.Flag = true;
                        odgovor.Podaci = soPretraziUgovor.Result;
                        odgovor.Poruka = "Sistem je našao ugovore po zadatim kriterijumima";
                    }
                    else
                    {
                        odgovor.Flag = false;
                        odgovor.Podaci = soPretraziUgovor.Result;
                        odgovor.Poruka = "Sistem ne može da nađe ugovor";
                    }
                    break;
            }
            return odgovor;


        }


        public void Stop()
        {
            if (klijentskiSocket != null)
            {
                klijentskiSocket.Shutdown(SocketShutdown.Both);
                klijentskiSocket.Dispose();
                klijentskiSocket = null;
                Debug.WriteLine(">>>> Ugasen klijentski soket.");
            }
        }
    }
}
