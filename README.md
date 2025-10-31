
```
/ singleton (instensier un servcie une fois une connexion qui servira tout le long du code) 
/* Configurer les service (dans le singleton)
 *ici on autorise les var
 * cree une configuration avec configBulder aller chercher dans le directorie courrant
 * allelr chercher dans le json
 * c'est une oufferture unique grace au singleton (on l'ouvre qu'une fois et on la ferme une fois)
 * on cree une autre service ou on ajoute transient qui permet de donner une durée de vie pour la class
 * on fait en sorte que la classe dur ele long de la requette -> on luui donne la class DBconnexion 
 * Service.Provider -> vas  chercher les services < Le service a reucpere >
 * on est de l'injection de dépendence (on ne gere pas la dependance il crée et supprime quand il le faut)
 *  PAS DE new a aucun moment
 *
 * il faut fair une connexion a la base de donnée
 * L'instance vas "mourir" mais se quelle utilise est toujours en vie
 *
 * On doit cree une transaction - Un début et une fin
 *
 * 
 * crée une transaction sur la connexion
 * on utilise await (voir ca sera a quoi)
 *On commence par insert le tableau Classe car elle n'as pas besoin des autre tableau
 * On utilise le parametre pour ne pas lire le SQL afin d'eviter le aking 
 * Returning ID -> permet de recupere l'id et genre l'id pour une meilleur performence
 * on fait appel a la base de données plus qu'au programme pour allerger le programme afin que le code tourne plus simpement
 *
 * 
 *Insert Detail  -> voir code prof 
 * le plus complqieur
 * car injection sql + injection de dependence
 * 
 *
 * COmmit
 *Valider les infos dans le tunel
 * son inverse est rolback (pour annuler la transaction)
 *
 * 

 */

```


je suis un concescionaire d evoiture je possede un parc de plusieur voiture mon fournisseur me fournit d'ailleur les données necessair epour enregistres les voiture je dois avoir un nouveau logiciel qui reportorie la conssetion, il y a lels voiture que je vend et les voiture que j'ai vendu:
les voitrue vendue sont associé a un cleint pour gere la garantie 
sir m'outil je doit pouvoir recup la liste de voiture , l'etaty vendu ou a vendre , si elle ssont vendu a qui (contact du client nom prenon , num , email)
il y a le prix des voiture HT et TTC TVA de 20% 
j'aurais la source de données CSV que je doit rentrer dans la base de donnée  !!! a nepas rentree plusieur fois !!!!!
rendu sur GIT



 "
