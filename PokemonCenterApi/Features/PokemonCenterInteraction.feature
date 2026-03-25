Feature: PokemonCenterInteraction

Scenario: Created pokemon name matches the POST response body
	When I add a new pokemon with name 'Jolteon'
	Then the response status code is '200'
	 And the created pokemon name is 'Jolteon'

Scenario: Add pokemon and retrieve it by id
	When I add a new pokemon with name 'Eevee'
	 And I get pokemon 'Eevee' by its id
	Then the response status code is '200'
	 And the returned pokemon name is 'Eevee'

Scenario: Delete an existing pokemon
	When I add a new pokemon with name 'Gengar'
	 And I delete 'Gengar' pokemon by its id
	Then the response status code is '200'

Scenario: Retrieve a deleted pokemon returns not found
	When I add a new pokemon with name 'Vulpix'
	 And I delete 'Vulpix' pokemon by its id
	 And I try to get non-existing pokemon 'Vulpix' by its id
	Then the response status code is '404'
	 And the error message is 'Pet not found'

Scenario: Two pokemon with the same name can be added
	When I add a new pokemon with name 'Ditto'
	 And I add a new pokemon with name 'Ditto'
	Then the response status code is '200'

Scenario: Get a pokemon that was never added returns not found
	Given pokemon 'Fennekin' is registered with id '999999999'
	When I try to get non-existing pokemon 'Fennekin' by its id
	Then the response status code is '404'
	 And the error message is 'Pet not found'

Scenario: Delete an already deleted pokemon returns not found
	When I add a new pokemon with name 'Braixen'
	 And I delete 'Braixen' pokemon by its id
	 And I try to delete non-existing 'Braixen' pokemon by its id
	Then the response status code is '404'

Scenario Outline: Add pokemon with various names and retrieve by id
	When I add a new pokemon with name '<name>'
	 And I get pokemon '<name>' by its id
	Then the response status code is '200'
	 And the returned pokemon name is '<name>'

	Examples:
		| name      |
		| Dratini   |
		| Dragonair |
		| Dragonite |

Scenario: Multiple pokemon are tracked independently by name
	When I add a new pokemon with name 'Flareon'
	 And I add a new pokemon with name 'Vaporeon'
	 And I get pokemon 'Flareon' by its id
	Then the response status code is '200'
	 And the returned pokemon name is 'Flareon'

Scenario Outline: Deleted pokemon cannot be retrieved
	When I add a new pokemon with name '<name>'
	 And I delete '<name>' pokemon by its id
	 And I try to get non-existing pokemon '<name>' by its id
	Then the response status code is '404'
	 And the error message is 'Pet not found'

	Examples:
		| name     |
		| Umbreon  |
		| Glaceon  |
