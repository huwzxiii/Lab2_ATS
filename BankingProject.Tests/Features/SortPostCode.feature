Feature: Sort customers by Post Code
    As a Bank Manager of XYZ Bank
    I want to sort the customers list by the "Post Code" column
    So that I can quickly find customers from the same postal area

    Background:
        Given I open the XYZ Bank login page
        And I log in as Bank Manager
        And I open the Customers tab

    @smoke
    Scenario: First click on Post Code sorts customers in descending order
        When I click the "Post Code" column header
        Then the customers are sorted by Post Code in descending order
        And the Post Code column shows the "up" sort indicator

    Scenario: Second click on Post Code sorts customers in ascending order
        When I click the "Post Code" column header 2 times
        Then the customers are sorted by Post Code in ascending order
        And the Post Code column shows the "down" sort indicator

    Scenario Outline: Sort direction toggles on every click
        When I click the "Post Code" column header <clicks> times
        Then the customers are sorted by Post Code in <order> order

        Examples:
            | clicks | order      |
            | 1      | descending |
            | 2      | ascending  |
            | 3      | descending |
            | 4      | ascending  |

    Scenario: Default customers are shown in the expected Post Code order
        When I click the "Post Code" column header 2 times
        Then the Post Codes are displayed in the following order:
            | Post Code |
            | E55555    |
            | E55656    |
            | E725JB    |
            | E859AB    |
            | E89898    |

    Scenario: A newly added customer takes the correct place after sorting
        Given I add a customer with First Name "Nadia", Last Name "Tester" and Post Code "E00001"
        And I open the Customers tab
        When I click the "Post Code" column header 2 times
        Then the customers are sorted by Post Code in ascending order
        And the first customer in the list has Post Code "E00001"
        When I click the "Post Code" column header
        Then the customers are sorted by Post Code in descending order
        And the last customer in the list has Post Code "E00001"
