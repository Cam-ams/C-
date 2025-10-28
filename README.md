"# C-" 


// singleton (instensier un servcie une fois une connexion qui servira tout le long du code) 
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
 */
