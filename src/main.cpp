#include <Arduino.h>
#include <MicroOscSlip.h>
MicroOscSlip<128> monOsc(&Serial);

unsigned long monChronoDepart ;

#include <M5_PbHub.h>
M5_PbHub myPbHub;


#define KEY_CHANNEL 0
#define ANGLE_CHANNEL 1

#include <FastLED.h>
CRGB monPixel;


void setup() {
  Serial.begin(115200);
  myPbHub.begin();
  Wire.begin();
  FastLED.addLeds<WS2812,27,GRB>( & monPixel, 1 );
  myPbHub.setPixelCount( KEY_CHANNEL , 1);

  monPixel = CRGB(255,0 ,0 );
  FastLED.show();
  delay(1000);

  monPixel = CRGB(255,255 ,0 );
  FastLED.show();
  delay(1000);

  monPixel = CRGB(0,255,0 );
  FastLED.show();
  delay(1000);

  monPixel = CRGB(0,0,0 );
  FastLED.show();
  delay(1000);



}

void myOscMessageParser(MicroOscMessage & receivedOscMessage) {
  if (receivedOscMessage.checkOscAddress("/pixel")) {  
       int premierArgument = receivedOscMessage.nextAsInt(); 
       int deuxiemerArgument = receivedOscMessage.nextAsInt(); 
       int troisiemerArgument = receivedOscMessage.nextAsInt(); 
       myPbHub.setPixelColor( KEY_CHANNEL , 0 , premierArgument,deuxiemerArgument,troisiemerArgument );

   } else if (receivedOscMessage.checkOscAddress("/key")) {  
    int premierArgument = receivedOscMessage.nextAsInt(); 
    int deuxiemerArgument = receivedOscMessage.nextAsInt(); 
    int troisiemerArgument = receivedOscMessage.nextAsInt();
    myPbHub.setPixelColor( KEY_CHANNEL , 0 , premierArgument,deuxiemerArgument,troisiemerArgument );
 }
}

void loop() {

  monOsc.onOscMessageReceived(myOscMessageParser);
  
  if ( millis() - monChronoDepart >= 20) { 
    monChronoDepart = millis(); 
    int maLectureKey = myPbHub.digitalRead(KEY_CHANNEL);
    int maLectureAngle = myPbHub.analogRead(ANGLE_CHANNEL);

    monOsc.sendInt( "/key" ,  maLectureKey);
    monOsc.sendInt( "/angle" , maLectureAngle);
    
    // ici le code est ralenti
    // ... METTRE ici le code à ralentir


  }
}

