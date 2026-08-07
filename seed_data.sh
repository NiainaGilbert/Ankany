#!/bin/bash

# Configuration
API_URL="http://localhost:7213/api"
PASSWORD="Ankany2026!"

echo "=========================================="
echo "    Script d'injection de données Ankany  "
echo "=========================================="

# Fonction pour enregistrer un utilisateur et récupérer son token
register_user() {
    local email=$1
    local role=$2
    
    response=$(curl -s -X POST "$API_URL/auth/register" -H "Content-Type: application/json" -d "{\"email\":\"$email\",\"password\":\"$PASSWORD\",\"role\":\"$role\"}")
    
    # Extraction du token en utilisant Python (présent sur la plupart des systèmes)
    token=$(echo $response | python3 -c "import sys,json; data=json.load(sys.stdin); print(data.get('token', ''))" 2>/dev/null)
    
    if [ -z "$token" ]; then
        # Essayer de se connecter si l'utilisateur existe déjà
        response=$(curl -s -X POST "$API_URL/auth/login" -H "Content-Type: application/json" -d "{\"email\":\"$email\",\"password\":\"$PASSWORD\"}")
        token=$(echo $response | python3 -c "import sys,json; data=json.load(sys.stdin); print(data.get('token', ''))" 2>/dev/null)
    fi
    
    echo "$token"
}

echo -e "\n[1/5] Création des utilisateurs..."
LOG_TOKEN=$(register_user "logistique1@ankany.mg" "Logistique")
PROF_RAKOTO_TOKEN=$(register_user "prof.rakoto@ankany.mg" "Professeur")
PROF_RABE_TOKEN=$(register_user "prof.rabe@ankany.mg" "Professeur")
PROF_ANDRIA_TOKEN=$(register_user "prof.andria@ankany.mg" "Professeur")
ASSO_BDE_TOKEN=$(register_user "asso.bde@ankany.mg" "Association")
ASSO_SPORT_TOKEN=$(register_user "asso.sportif@ankany.mg" "Association")

echo "Utilisateurs créés."

echo -e "\n[2/5] Mise à jour des profils..."
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Hery Razafindrakoto","telephone":"0341000001"}' > /dev/null
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $PROF_RAKOTO_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Jean Rakoto","telephone":"0341000002"}' > /dev/null
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $PROF_RABE_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Marie Rabe","telephone":"0341000003"}' > /dev/null
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $PROF_ANDRIA_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Faly Andriamahefa","telephone":"0341000004"}' > /dev/null
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $ASSO_BDE_TOKEN" -H "Content-Type: application/json" -d '{"nom":"BDE Ankany","telephone":"0341000005"}' > /dev/null
curl -s -X PUT "$API_URL/users/me" -H "Authorization: Bearer $ASSO_SPORT_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Club Sportif","telephone":"0341000006"}' > /dev/null
echo "Profils mis à jour."

echo -e "\n[3/5] Création des équipements..."
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Vidéoprojecteur"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Tableau blanc"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Système audio"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Climatisation"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Prises électriques"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Wifi haut débit"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Écran interactif"}' > /dev/null
curl -s -X POST "$API_URL/equipements" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Micro sans fil"}' > /dev/null
echo "Équipements créés."

echo -e "\n[4/5] Création des salles..."
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Amphi Rainilaiarivony","capacite":200,"batiment":"Bâtiment A","disponible":true,"equipementIds":[1,3,4,7,8]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle B101","capacite":40,"batiment":"Bâtiment B","disponible":true,"equipementIds":[1,2,4,5,6]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle B102","capacite":35,"batiment":"Bâtiment B","disponible":true,"equipementIds":[2,4,5]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle B103","capacite":30,"batiment":"Bâtiment B","disponible":true,"equipementIds":[1,2,4,5,6]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Labo Informatique","capacite":25,"batiment":"Bâtiment C","disponible":true,"equipementIds":[1,4,5,6]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle de Conférence","capacite":80,"batiment":"Bâtiment A","disponible":true,"equipementIds":[1,3,4,6,7,8]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle C201","capacite":50,"batiment":"Bâtiment C","disponible":true,"equipementIds":[1,2,4,5]}' > /dev/null
curl -s -X POST "$API_URL/salles" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"nom":"Salle de Réunion","capacite":15,"batiment":"Bâtiment A","disponible":false,"equipementIds":[2,4,6]}' > /dev/null
echo "Salles créées."

echo -e "\n[5/5] Création de réservations et indisponibilités..."
# Réservations
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $PROF_RAKOTO_TOKEN" -H "Content-Type: application/json" -d '{"salleId":2,"periode":"2026-08-11T08:00:00","motif":"Cours de Mathématiques - L1"}' > /dev/null
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $PROF_RAKOTO_TOKEN" -H "Content-Type: application/json" -d '{"salleId":2,"periode":"2026-08-12T08:00:00","motif":"Cours de Mathématiques - L1"}' > /dev/null
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $PROF_RABE_TOKEN" -H "Content-Type: application/json" -d '{"salleId":1,"periode":"2026-08-11T10:00:00","motif":"Cours magistral Physique - L1"}' > /dev/null
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $PROF_ANDRIA_TOKEN" -H "Content-Type: application/json" -d '{"salleId":5,"periode":"2026-08-11T08:00:00","motif":"TP Programmation Java - L2"}' > /dev/null
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $ASSO_BDE_TOKEN" -H "Content-Type: application/json" -d '{"salleId":1,"periode":"2026-08-15T14:00:00","motif":"Assemblée générale BDE"}' > /dev/null
curl -s -X POST "$API_URL/reservations" -H "Authorization: Bearer $ASSO_SPORT_TOKEN" -H "Content-Type: application/json" -d '{"salleId":6,"periode":"2026-08-14T16:00:00","motif":"Réunion organisation tournoi"}' > /dev/null

# Approbation automatique de quelques réservations
curl -s -X PATCH "$API_URL/reservations/1/approve" -H "Authorization: Bearer $LOG_TOKEN" > /dev/null
curl -s -X PATCH "$API_URL/reservations/2/approve" -H "Authorization: Bearer $LOG_TOKEN" > /dev/null
curl -s -X PATCH "$API_URL/reservations/3/approve" -H "Authorization: Bearer $LOG_TOKEN" > /dev/null

# Indisponibilités
curl -s -X POST "$API_URL/indisponibilites" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"salleId":1,"periode":"2026-08-18T08:00:00","motif":"Travaux de rénovation"}' > /dev/null
curl -s -X POST "$API_URL/indisponibilites" -H "Authorization: Bearer $LOG_TOKEN" -H "Content-Type: application/json" -d '{"salleId":6,"periode":"2026-08-22T08:00:00","motif":"Inspection sécurité incendie"}' > /dev/null

echo "Réservations et indisponibilités ajoutées."
echo -e "\n=== INJECTION TERMINÉE ==="
