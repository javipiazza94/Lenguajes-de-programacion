package calculadora7;

import org.junit.runner.RunWith; 
import org.junit.runners.Suite; 
import org.junit.runners.Suite.SuiteClasses;

import calculadora5.CalculadoraTest;
import calculadora6.CalculadoraParametroTest; 
 
@RunWith(Suite.class) 
@SuiteClasses({ CalculadoraParametroTest.class, CalculadoraTest.class }) 
public class TestSuite {

	
}
