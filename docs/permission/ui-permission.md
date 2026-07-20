# 🖥️ UI-seitige Berechtigungskontrolle (Permissions)

## 🔑 Permission Directive

Für die Anzeige von Komponenten wurde ein `PermissionDirective` implementiert.  
Nur Benutzer mit entsprechender Berechtigung sehen den jeweiligen Inhalt.  

## 🚦 Permission Guard

Für die Routing-Logik wurde ein `PermissionGuard` implementiert.  
Benutzer ohne die nötige Berechtigung können die Seite nicht öffnen.

## 🛑 Alte API-basierte Berechtigungsprüfung

Früher wurden Berechtigungen über API-Endpunkte geprüft, was zu vielen unnötigen API-Aufrufen führte.  
Dieses System wurde daher vorerst abgeschafft.

## ⚡ Verbesserte Performance durch globalen State

Stattdessen werden alle Berechtigungen und die des aktuellen Benutzers **vor dem Laden der Seite** abgefragt und im globalen State gespeichert.  
Die Berechtigungsprüfungen erfolgen dann ausschließlich über diesen State, was die Performance deutlich verbessert.

## 🔐 Sicherheit auf Backend-Ebene

Sollte eine Seite oder ein Inhalt trotz fehlender Berechtigung dennoch zugänglich sein, verhindert die Backend-Prüfung der Berechtigungen jegliche unautorisierte Aktionen.

## 🚧 Status der Implementierung

Zum Zeitpunkt dieser Dokumentation ist das UI-Berechtigungssystem noch in Entwicklung.  
Aktuell findet die Berechtigungsprüfung nur im Backend statt.  
Sobald das UI-System fertiggestellt ist, wird diese Dokumentation entsprechend ergänzt.
