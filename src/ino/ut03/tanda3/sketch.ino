#define btn1 2
#define btn2 3
#define led1 4
#define led2 5
#define BLINK_MS 500
//3.1 definidos botones, leds y el parpadeo con BLINK_MS a 500 ms
void setup() // Runs only once, at startup
{
pinMode(btn1, INPUT_PULLUP);
pinMode(btn2, INPUT_PULLUP);
pinMode(led1, OUTPUT);
pinMode(led2, OUTPUT);

}

void loop() // Runs continuously after setup()
{
    if (!digitalRead(btn1)) 
    {
        digitalWrite(led1, HIGH); 
        delay(BLINK_MS); 
        digitalWrite(led1, LOW); 
        delay(BLINK_MS); 
    }
    else if (!digitalRead(btn2)) 
    {
        digitalWrite(led2, HIGH); 
        delay(BLINK_MS); 
        digitalWrite(led2, LOW); 
        delay(BLINK_MS);
    }
}
