Feature: GenerateDispose Attribute

Attribute for implementing boilerplate-code of the IDisposable pattern.

Scenario Outline: an object of a sealed Dispose-generated orphan class is disposed
  Given a sealed Dispose-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a non-sealed Dispose-generated orphan class is disposed
  Given a non-sealed Dispose-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a sealed Dispose-generated child of a Dispose-generated orphan class is disposed
  Given a sealed Dispose-generated child of a Dispose-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class did not generate its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a non-sealed Dispose-generated child of a Dispose-generated orphan class is disposed
  Given a non-sealed Dispose-generated child of a Dispose-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class did not generate its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a sealed Dispose-generated child of a Disposable non-generated orphan class is disposed
  Given a sealed Dispose-generated child of a Disposable non-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class did not generate its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a non-sealed Dispose-generated child of a Disposable non-generated orphan class is disposed
  Given a non-sealed Dispose-generated child of a Disposable non-generated orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class did not generate its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a sealed Dispose-generated child of an orphan class with an irrelevant attribute is disposed
  Given a sealed Dispose-generated child of a Serializable orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a non-sealed Dispose-generated child of an orphan class with an irrelevant attribute is disposed
  Given a non-sealed Dispose-generated child of a Serializable orphan class is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a Dispose-generated generic-class with 1 type-parameter is disposed
  Given a Dispose-generated generic-class with 1 type-parameter is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |

Scenario Outline: an object of a Dispose-generated generic-class with 2 type-parameters is disposed
  Given a Dispose-generated generic-class with 2 type-parameters is instantiated
  When the Dispose method of that class is called <Times> times
  Then the Dispose-implementation has been called exactly once
  And that class generated its own Dispose method
Examples:
| Times |
|     1 |
|     2 |
