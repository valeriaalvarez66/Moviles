import 'package:flutter/material.dart';

void main() {
  runApp(const MainApp());
}

class MainApp extends StatelessWidget {
  const MainApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      home: Scaffold(
        appBar: AppBar(
          title: const Text('Flutter layout Demo'),
          backgroundColor: Colors.white,
          centerTitle: true,
        ),
        body: ListView(
          children: [
            // Imagen principal
            Image.asset(
              'assets/images/zootopia.jpeg',
              fit: BoxFit.cover,
            ),

            // Título y subtítulo con rating
            Padding(
              padding: const EdgeInsets.all(16.0),
              child: Row(
                children: [
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: const [
                        Text(
                          "Zootopia Friends",
                          style: TextStyle(
                            fontWeight: FontWeight.bold,
                            fontSize: 20,
                          ),
                        ),
                        SizedBox(height: 5),
                        Text(
                          "Judy Hopps & Nick Wilde",
                          style: TextStyle(
                            color: Colors.grey,
                          ),
                        ),
                      ],
                    ),
                  ),
                  const Icon(
                    Icons.star,
                    color: Colors.red,
                  ),
                  const Text("99"),
                ],
              ),
            ),

            // Sección de botones
            Padding(
              padding: const EdgeInsets.symmetric(vertical: 10),
              child: Row(
                mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                children: [
                  _buildButton(Icons.call, "CALL"),
                  _buildButton(Icons.near_me, "ROUTE"),
                  _buildButton(Icons.share, "SHARE"),
                ],
              ),
            ),

            // Texto descriptivo
            const Padding(
              padding: EdgeInsets.all(16.0),
              child: Text(
                "Judy Hopps, la primera conejita en unirse al "
                "departamento de policía de Zootopia, se asocia con "
                "Nick Wilde, un zorro astuto. Juntos resuelven misterios, "
                "demostrando que cualquiera puede ser lo que quiera ser, "
                "sin importar los estereotipos ni prejuicios.",
                softWrap: true,
              ),
            ),
          ],
        ),
      ),
    );
  }

  // Método para crear botones con íconos
  Column _buildButton(IconData icon, String label) {
    return Column(
      children: [
        Icon(icon, color: Colors.purple),
        const SizedBox(height: 5),
        Text(
          label,
          style: const TextStyle(
            color: Colors.purple,
          ),
        ),
      ],
    );
  }
}
