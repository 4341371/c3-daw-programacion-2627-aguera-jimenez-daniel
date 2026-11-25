//Daniel Agüera Jiménez
// Definición de pins utilizados
#define BOTON 3
#define LUZ_1 4
#define LUZ_2 5

#define BLINK_MS 150 // Periodo de tiempo de parpadeo

// Estados en los que pueden estar las luces
#define EST_APAGA   0
#define EST_BLINK_1 1
#define EST_BLINK_2 2
#define EST_FIJO_1  3
#define EST_FIJO_2  4
 

void setup() 
{
  // Configuración de pines como entrada o salida
  pinMode(LUZ_1, OUTPUT);
  pinMode(LUZ_2, OUTPUT);
  pinMode(BOTON, INPUT_PULLUP);

  // Inicialmente, ambos LED estarán apagados
  digitalWrite(LUZ_1, LOW);
  digitalWrite(LUZ_2, LOW);
  // inicializacion de la variable
   estado(EST_APAGA)
}

void loop()
{
  delay(10); // Pequeña espera para no saturar el emulador
 //Checkboton
    CheckBOTON();

  //if (!digitalRead(BOTON))
  {
    // Encender ambos LED
    //digitalWrite(LUZ_1, HIGH);
    //digitalWrite(LUZ_2, HIGH);
   // delay(BLINK_MS);
    // Apagar ambos LED
   // digitalWrite(LUZ_1, LOW);
    //digitalWrite(LUZ_2, LOW);
   // delay(BLINK_MS);
    // Espera a que el botón se libere, para seguir
    //EsperarBOTON();
   
  }
}

// Espera hasta que el botón se libera
void EsperarBOTON()
{
  do
  {
    delay(10); // entre comprobación y comprobacion espera un poco
  }
  while (!digitalRead(BOTON));
}

void CheckBOTON(byte boton)
{

  if (!digitalRead(BOTON))
  {
{
    // Encender ambos LED
    //digitalWrite(LUZ_1, HIGH);
    //digitalWrite(LUZ_2, HIGH);
   // delay(BLINK_MS);
    // Apagar ambos LED
   // digitalWrite(LUZ_1, LOW);
    //digitalWrite(LUZ_2, LOW);
   // delay(BLINK_MS);
    // Espera a que el botón se libere, para seguir
    //EsperarBOTON();
  }
  


}


